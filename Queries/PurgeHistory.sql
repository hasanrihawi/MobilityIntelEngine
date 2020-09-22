Truncate SpecificationHourly;
Truncate EditionHourly;

Truncate SpecificationDaily;
Truncate EditionDaily;

Truncate SpecificationMonthly;
Truncate EditionMonthly;

Truncate BrandHourly;

Update Editions Set 
		Open = 0,
        Close = 0,
        Highest = 0,
        Lowest = 0,
        CurrentAverage = 0,
        Ratio = 0;