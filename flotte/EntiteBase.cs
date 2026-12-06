namespace flotte
{
    /// <summary>
    /// Classe mère abstraite de toutes les entités de la base de données.
    /// </summary>
    internal abstract class EntiteBase
    {
        public int Id { get; set; }

        public EntiteBase()
        {
        }
    }
}
