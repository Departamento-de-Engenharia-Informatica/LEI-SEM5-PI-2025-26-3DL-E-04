using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DDDSample1.Domain.Shared;

namespace DDDSample1.Domain.ShippingAgents
{
    public class ShippingAgentOService
    {
        private readonly IShippingAgentORepository _repo;
        private readonly IUnitOfWork _unitOfWork;

        public ShippingAgentOService(IShippingAgentORepository repo, IUnitOfWork unitOfWork)
        {
            _repo = repo;
            _unitOfWork = unitOfWork;
        }

        public async Task<ShippingAgentOrganizationDto> RegisterOrganizationAsync(CreatingShippingAgentOrganizationDto dto)
        {
            // Check for unique identifier
            var existing = await _repo.FindByIdAsync(new ShippingAgentOrganizationId(dto.Identifier));
            if (existing != null)
                throw new BusinessRuleValidationException("Organization with this identifier already exists.");

            var representatives = dto.Representatives.Select(r => new ShippingAgentRepresentative(
                new ShippingAgentRepresentativeId(Guid.NewGuid().ToString()),
                new RepName(r.Name),
                new CitizenId(r.CitizenId),
                new Nationality(r.Nationality),
                new RepEmail(r.Email),
                new RepPhone(r.Phone)
            )).ToList();

            var organization = new ShippingAgentOrganization(
                new ShippingAgentOrganizationId(dto.Identifier),
                new LegalName(dto.LegalName),
                dto.AlternativeNames?.Select(n => new AlternativeName(n)).ToList() ?? new List<AlternativeName>(),
                new Address(dto.Address),
                new TaxNumber(dto.TaxNumber),
                representatives);

            await _repo.AddAsync(organization);
            await _unitOfWork.CommitAsync();

            return new ShippingAgentOrganizationDto
            {
                Id = organization.Id.AsString(),
                LegalName = organization.LegalName.Value,
                AlternativeNames = organization.AlternativeNames.Select(n => n.Value).ToList(),
                Address = organization.Address.Value,
                TaxNumber = organization.TaxNumber.Value,
                Representatives = organization.Representatives.Select(r => new ShippingAgentRepresentativeDto
                {
                    Id = r.Id.AsString(),
                    Name = r.Name.Value,
                    CitizenId = r.CitizenId.Value,
                    Nationality = r.Nationality.Value,
                    Email = r.Email.Value,
                    Phone = r.Phone.Value
                }).ToList()
            };
        }
    }

    public class CreatingShippingAgentOrganizationDto
    {
        public string Identifier { get; set; }
        public string LegalName { get; set; }
        public List<string> AlternativeNames { get; set; }
        public string Address { get; set; }
        public string TaxNumber { get; set; }
        public List<CreatingShippingAgentRepresentativeDto> Representatives { get; set; }
    }

    public class CreatingShippingAgentRepresentativeDto
    {
        public string Name { get; set; }
        public string CitizenId { get; set; }
        public string Nationality { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
    }

    public class ShippingAgentOrganizationDto
    {
        public string Id { get; set; }
        public string LegalName { get; set; }
        public List<string> AlternativeNames { get; set; }
        public string Address { get; set; }
        public string TaxNumber { get; set; }
        public List<ShippingAgentRepresentativeDto> Representatives { get; set; }
    }

    public class ShippingAgentRepresentativeDto
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string CitizenId { get; set; }
        public string Nationality { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
    }
}