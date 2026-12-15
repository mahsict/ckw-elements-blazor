export function connectField(element, reference) {
  const root = element.closest('.ckw-select') ?? element;
  const form =
    root.querySelector('[data-ckw-validation]')?.form ?? element.form ?? element.closest('form');
  const interaction = element.matches('.ckw-select__trigger')
    ? connectSelect(element, reference)
    : element.hasAttribute('data-ckw-segments')
      ? connectSegments(element)
      : null;
  let disposed = false;
  const reset = () =>
    queueMicrotask(() => {
      if (!disposed) reference.invokeMethodAsync('ResetFromBrowser').catch(report);
    });
  form?.addEventListener('reset', reset);
  const invalid = (event) => {
    if (!event.target.matches('[data-ckw-validation]')) return;
    event.preventDefault();
    if (element.matches('button')) element.focus();
    else element.querySelector('[role=radio]:not(:disabled)')?.focus();
  };
  root.addEventListener('invalid', invalid, true);
  const observer = new MutationObserver(() => {
    if (!element.isConnected) dispose();
  });
  observer.observe(document.body, { childList: true, subtree: true });
  function dispose() {
    disposed = true;
    form?.removeEventListener('reset', reset);
    root.removeEventListener('invalid', invalid, true);
    interaction?.dispose();
    observer.disconnect();
  }
  return { dispose };
}

export function syncField(element, value) {
  if (element instanceof HTMLInputElement) {
    if (element.type === 'checkbox') {
      element.checked = value === true;
      element.indeterminate = value === null;
    } else if (element.value !== (value ?? '')) {
      element.value = value ?? '';
    }
  } else if (element.getAttribute('role') === 'radiogroup') {
    for (const radio of element.querySelectorAll('input[type=radio]')) {
      radio.checked = radio.value === value;
    }
  }
}

const selects = new WeakMap();
const segments = new WeakMap();

function connectSelect(trigger, reference) {
  const popup = document.getElementById(trigger.getAttribute('aria-controls'));
  if (!popup || typeof popup.showPopover !== 'function') {
    throw new Error('CKW Select requires a browser supporting the Popover API.');
  }
  let open = false;
  let restore = true;
  let query = '';
  let lastType = 0;
  let startAtEnd = false;
  let pendingSearch = '';
  const choices = () => [...popup.querySelectorAll('[role=option]:not([data-disabled])')];
  const request = (value) => reference.invokeMethodAsync('RequestOpen', value).catch(report);
  const highlight = (option) => {
    for (const candidate of choices())
      candidate.toggleAttribute('data-highlighted', candidate === option);
    option?.focus({ preventScroll: true });
    option?.scrollIntoView({ block: 'nearest' });
  };
  const search = (key) => {
    const now = performance.now();
    query = now - lastType > 700 ? key : query + key;
    lastType = now;
    const needle = [...query].every((c) => c === key) ? key : query;
    const items = choices();
    const start = Math.max(
      0,
      items.indexOf(document.activeElement) + (needle.length === 1 ? 1 : 0),
    );
    const ordered = [...items.slice(start), ...items.slice(0, start)];
    const match = ordered.find((o) =>
      o.textContent.trim().toLocaleLowerCase().startsWith(needle.toLocaleLowerCase()),
    );
    if (match) highlight(match);
  };
  const keydown = (event) => {
    if (trigger.disabled) return;
    const key = event.key;
    if (key === 'Tab' && open) {
      restore = false;
      trigger.focus();
      request(false);
      return;
    }
    if (key === 'Escape' && open) {
      event.preventDefault();
      event.stopPropagation();
      request(false);
      return;
    }
    if (['ArrowDown', 'ArrowUp', 'Home', 'End', 'Enter', ' '].includes(key)) {
      event.preventDefault();
      if (!open) {
        startAtEnd = key === 'ArrowUp' || key === 'End';
        request(true);
        return;
      }
      const items = choices();
      if (!items.length) return;
      const index = items.indexOf(document.activeElement);
      if (key === 'Enter' || key === ' ') {
        if (index >= 0)
          reference
            .invokeMethodAsync('ChooseFromBrowser', items[index].dataset.value)
            .catch(report);
      } else {
        const next =
          key === 'Home'
            ? 0
            : key === 'End'
              ? items.length - 1
              : (index + (key === 'ArrowUp' ? -1 : 1) + items.length) % items.length;
        highlight(items[next]);
      }
    } else if (key.length === 1 && !event.ctrlKey && !event.altKey && !event.metaKey) {
      if (open) search(key);
      else {
        pendingSearch += key;
        request(true);
      }
    }
  };
  const outside = (event) => {
    if (open && !popup.contains(event.target) && !trigger.contains(event.target)) {
      restore = false;
      request(false);
    }
  };
  const pointer = (event) => {
    const option = event.target.closest('[role=option]:not([data-disabled])');
    if (option) highlight(option);
  };
  const position = () => {
    if (!open) return;
    const rect = trigger.getBoundingClientRect();
    const gap = parseFloat(getComputedStyle(trigger).getPropertyValue('--spacing-xs')) || 0;
    popup.style.setProperty('--ckw-select-trigger-width', `${rect.width}px`);
    const below = window.innerHeight - rect.bottom - gap;
    const above = rect.top - gap;
    const useBelow = below >= Math.min(popup.scrollHeight, 320) || below >= above;
    popup.style.setProperty(
      '--ckw-select-available-height',
      `${Math.max(0, Math.min(320, useBelow ? below : above))}px`,
    );
    popup.style.left = `${Math.max(gap, Math.min(rect.left, window.innerWidth - popup.offsetWidth - gap))}px`;
    popup.style.top = `${useBelow ? rect.bottom + gap : Math.max(gap, rect.top - popup.offsetHeight - gap)}px`;
  };
  const resize = new ResizeObserver(position);
  resize.observe(trigger);
  trigger.addEventListener('keydown', keydown);
  popup.addEventListener('keydown', keydown);
  popup.addEventListener('pointermove', pointer);
  document.addEventListener('pointerdown', outside, true);
  window.addEventListener('resize', position);
  window.addEventListener('scroll', position, true);
  const controller = {
    sync(next, value) {
      const changed = next !== open;
      open = next;
      const native = trigger.closest('.ckw-select').querySelector('[data-ckw-validation]');
      native.value = value ?? '';
      if (open) {
        if (!popup.matches(':popover-open')) popup.showPopover();
        position();
        if (changed) {
          restore = true;
          const items = choices();
          highlight(
            items.find((o) => o.dataset.value === value) ?? (startAtEnd ? items.at(-1) : items[0]),
          );
          for (const key of pendingSearch) search(key);
          pendingSearch = '';
          startAtEnd = false;
        }
      } else if (popup.matches(':popover-open')) {
        query = '';
        const wasInside = popup.contains(document.activeElement);
        popup.hidePopover();
        if (restore && wasInside) trigger.focus();
      }
    },
    dispose() {
      resize.disconnect();
      trigger.removeEventListener('keydown', keydown);
      popup.removeEventListener('keydown', keydown);
      popup.removeEventListener('pointermove', pointer);
      document.removeEventListener('pointerdown', outside, true);
      window.removeEventListener('resize', position);
      window.removeEventListener('scroll', position, true);
      if (popup.matches(':popover-open')) popup.hidePopover();
      selects.delete(trigger);
    },
  };
  selects.set(trigger, controller);
  return controller;
}

export function syncSelect(trigger, open, value) {
  const controller = selects.get(trigger);
  if (!controller) throw new Error('CKW Select was not initialized.');
  controller.sync(open, value);
}

function connectSegments(root) {
  const indicator = root.querySelector('.ckw-segmented-control__indicator');
  let previous;
  let slideUntil = 0;
  const buttons = () => [...root.querySelectorAll('[role=radio]:not(:disabled)')];
  const measure = () => {
    const active = root.querySelector('[role=radio][aria-checked=true]');
    indicator.hidden = !active;
    if (!active) return;
    const remaining = Math.max(0, slideUntil - performance.now());
    indicator.classList.toggle('ckw-segmented-control__indicator--animated', remaining > 0);
    indicator.style.transitionDuration = `${remaining}ms`;
    indicator.style.width = `${active.offsetWidth}px`;
    indicator.style.transform = `translateX(${active.offsetLeft}px)`;
  };
  const resize = new ResizeObserver(measure);
  const observe = () => {
    resize.disconnect();
    resize.observe(root);
    for (const button of root.querySelectorAll('[role=radio]')) resize.observe(button);
    measure();
  };
  const mutation = new MutationObserver(observe);
  mutation.observe(root, {
    childList: true,
    subtree: true,
    attributes: true,
    attributeFilter: ['aria-checked'],
  });
  const keydown = (event) => {
    if (!['ArrowLeft', 'ArrowRight', 'ArrowUp', 'ArrowDown', 'Home', 'End'].includes(event.key))
      return;
    const items = buttons();
    const current = items.indexOf(document.activeElement);
    if (current < 0 || !items.length) return;
    event.preventDefault();
    let step = ['ArrowLeft', 'ArrowUp'].includes(event.key) ? -1 : 1;
    if (root.dir === 'rtl' && ['ArrowLeft', 'ArrowRight'].includes(event.key)) step *= -1;
    const index =
      event.key === 'Home'
        ? 0
        : event.key === 'End'
          ? items.length - 1
          : (current + step + items.length) % items.length;
    items[index].focus();
    items[index].click();
  };
  root.addEventListener('keydown', keydown);
  observe();
  const controller = {
    sync(value) {
      if (
        previous !== undefined &&
        previous !== value &&
        !matchMedia('(prefers-reduced-motion: reduce)').matches
      ) {
        slideUntil = performance.now() + 250;
      }
      previous = value;
      root.querySelector('[data-ckw-validation]').value = value ?? '';
      measure();
    },
    dispose() {
      resize.disconnect();
      mutation.disconnect();
      root.removeEventListener('keydown', keydown);
      segments.delete(root);
    },
  };
  segments.set(root, controller);
  return controller;
}

export function syncSegments(root, value) {
  const controller = segments.get(root);
  if (!controller) throw new Error('CKW SegmentedControl was not initialized.');
  controller.sync(value);
}

function report(error) {
  console.error('CKW field browser synchronization failed:', error);
}
