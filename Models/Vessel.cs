using System.ComponentModel.DataAnnotations;

namespace PortManagement.Models
{
    public class CreateVesselDto
    {
        [Required(ErrorMessage = "IMO number is required.")]
        public string IMO { get; set; }

        [Required(ErrorMessage = "Vessel name is required.")]
        public string VesselName { get; set; }

        public string VesselType { get; set; }

        public ShippingAgentOrganization Owner { get; set; }

    }

    public class UpdateVesselDto
    {
        public string? VesselName { get; set; } = null;
        public ShippingAgentOrganization? Owner { get; set; } = null;

    }

    public class VesselDto
    {
        public string IMO { get; set; }
        public string VesselName { get; set; }
        public VesselType VesselName { get; set; }
        public ShippingAgentOrganization Owner { get; set; }

    }

    public class Vessel
    {
        public string IMO { get; private set; }
        public string VesselName { get; private set; }
        public VesselType VesselName { get; private set; }
        public ShippingAgentOrganization Owner { get; private set; }

        public Vessel(CreateVesselDto dto)
        {
            ValidateInputs(dto.IMO, dto.VesselName, requireAllFields: true);
            
            IMO = dto.IMO;
            VesselName = dto.VesselName;
        }

        // public void UpdateVessel(UpdateVesselDto dto) idk if i should put it here  or in service file
        // {
        //     ValidateInputs(dto.VesselName, dto.VesselLocation, dto.Length, dto.Depth, dto.MaxDraft);

        //     if (dto.VesselName != null)
        //         VesselName = dto.VesselName;

        //     if (dto.VesselLocation != null)
        //         VesselLocation = dto.VesselLocation;

        // }

        private void ValidateInputs(
        string? IMO,
        string? name)
        {
            if (name != null)
            {
                if (string.IsNullOrWhiteSpace(name))
                    throw new ArgumentException("Vessel name cannot be empty.");
            }

            if (IMO != null)
            {
                if (string.IsNullOrWhiteSpace(IMO))
                    throw new ArgumentException("Vessel IMO cannot be empty.");
                if (!(imo.Length == 7 && imo.All(char.IsDigit)))
                    throw new ArgumentException("Vessel IMO must consists only of 7 digits.");
            }
        }
    }
}