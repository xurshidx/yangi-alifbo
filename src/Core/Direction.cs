namespace YangiAlifbo.Core
{
    /// <summary>O'girish yo'nalishi.</summary>
    public enum Direction
    {
        /// <summary>Kirill -> yangi lotin.</summary>
        CyrToLat,
        /// <summary>Lotin (eski yoki yangi) -> kirill.</summary>
        LatToCyr,
        /// <summary>Eski lotin -> yangi lotin.</summary>
        OldToNew,
        /// <summary>v3.4.0: apostroflarni bir xil qilish (o', g' -> ʻ, boshqa joyda ʼ); harflar o'zgarmaydi.</summary>
        Apostrophe
    }
}
