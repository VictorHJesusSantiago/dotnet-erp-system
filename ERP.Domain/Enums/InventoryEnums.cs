namespace ERP.Domain.Enums;

public enum StockMovementType
{
    Purchase,
    Sale,
    Transfer,
    Return,
    Adjustment,
    Manufacturing,
    Damaged,
    Expired,
    Count,
    Opening
}

public enum StockStatus
{
    Available,
    Reserved,
    Damaged,
    Expired,
    Quarantine,
    InTransit
}

public enum ProductStatus
{
    Active,
    Inactive,
    Discontinued,
    OutOfStock
}

public enum WarehouseZoneType
{
    Receiving,
    Storage,
    Picking,
    Packing,
    Shipping,
    Returns,
    Damaged,
    Quarantine
}

public enum BatchStatus
{
    Active,
    Expired,
    Consumed,
    Quarantine,
    Disposed
}

public enum UnitOfMeasure
{
    Piece,
    Box,
    Case,
    Pallet,
    Kg,
    Gram,
    Liter,
    Milliliter,
    Meter,
    Centimeter,
    Foot,
    Inch,
    Yard,
    Ton,
    Dozen,
    Roll,
    Bundle,
    Pack,
    Set
}
