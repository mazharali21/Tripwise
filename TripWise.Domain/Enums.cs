namespace TripWise.Domain;

public enum PriceUnit
{
    PerPerson,
    PerNight,
    PerDay,
    PerTrip,
    PerItem
}

public enum PreferenceType
{
    Accommodation,
    Dining,
    Activity,
    Transportation,
    Accessibility,
    Interest,
    Pace
}

public enum TransportationMode
{
    Bus,
    Train,
    Subway,
    Taxi,
    Rideshare,
    RentalCar,
    Ferry,
    Walking,
    Other
}

public enum LocalServiceType
{
    MobileNetwork,
    Mechanic,
    FuelStation,
    Medical,
    Pharmacy,
    Bank,
    Police,
    GuestHouse,
    Eatery,
    LocalFood
}

public enum TripStatus
{
    Draft,
    Planned,
    Completed,
    Cancelled
}
