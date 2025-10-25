using DDDSample.Domain.Shared;

namespace DDDSample.Domain.VesselVisitNotifications
{
    public class CargoManifest : ValueObject
    {
        public string Data { get; private set; }

        public CargoManifest(string data)
        {
            // Aquí puedes añadir validaciones, ej. no puede estar vacío si se envía
            if (string.IsNullOrWhiteSpace(data))
                data = "No manifest data provided."; // Valor por defecto

            Data = data;
        }

        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return Data;
        }
    }
}