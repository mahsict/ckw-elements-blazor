# CKW Elements — composing Razor components

Use the NuGet styles and imports from `llms-full.txt`. Prefer the built-in `Card`
and named fragments over custom panels. Keep footer actions outside linked cards.

```razor
<Card Padding="CardPadding.Large">
    <CardHeader>
        <Icon><IconCalendar /></Icon>
        <ChildContent><CardTitle>Abrechnung</CardTitle></ChildContent>
    </CardHeader>
    <CardContent>
        <KeyValueList>
            <KeyValueItem Total><Label>Total</Label><ChildContent>CHF 75.00</ChildContent></KeyValueItem>
        </KeyValueList>
    </CardContent>
    <CardFooter><Button Href="invoices">Rechnungen anzeigen</Button></CardFooter>
</Card>
```

For custom layout use semantic variables such as `--background-card`,
`--text-primary`, `--spacing-m` and `--border-radius-m`. Name all controls.
Check focus, keyboard navigation, errors and disabled states on a narrow screen.
