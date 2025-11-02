namespace CidadaniaInteligenteX.Domain.Common
{
    public abstract class EntityBase
    {
        public Guid Id { get; protected set; } = Guid.NewGuid();
        public DateTime CreatedAt { get; protected set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; protected set; }

        protected void AtualizarData()
        {
            UpdatedAt = DateTime.UtcNow;
        }
    }
}
