using DDDSample1.Domain.Shared;

namespace DDDSample1.Domain.StorageAreas
{
    public class StorageAreaId : EntityId
    {
        public StorageAreaId() : base(Guid.NewGuid()) { }

        public StorageAreaId(Guid value) : base(value) { }

        override
        protected object createFromString(string text)
        {
            return new Guid(text);
        }

        override
        public string AsString()
        {
            return Value.ToString();
        }

        override
        public Guid AsGuid()
        {
            return Value;
        }
    }
}
