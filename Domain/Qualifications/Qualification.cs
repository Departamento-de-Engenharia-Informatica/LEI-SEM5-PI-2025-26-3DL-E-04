using DDDSample.Domain.Shared;

namespace DDDSample.Domain.Qualifications
{
    public class Qualification : Entity<QualificationId>, IAggregateRoot
    {
        public string Code { get; private set; }
        public string Name { get; private set; }
        
        // (Otras propiedades como "Description" si las tienes)

        private Qualification() {} // Para EF Core

        public Qualification(QualificationId id, string code, string name)
        {
            this.Id = id;
            this.Code = code;
            this.Name = name;
        }
    }
}