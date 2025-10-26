using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DDDSample1.Domain.Shared;
using DDDSample1.Domain.Vessels;
using DDDSample1.Domain.ShippingAgentOrganization;

namespace DDDSample1.Domain.VesselVisitNotifications
{
    public class VesselVisitNotificationService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IVesselVisitNotificationRepository _VesselVisitNotificationRepository;
        private readonly IVesselRepository _vesselRepository;
        private readonly IShippingAgentORepository _shippingAgentORepository;

        public VesselVisitNotificationService(
            IUnitOfWork unitOfWork,
            IVesselVisitNotificationRepository VesselVisitNotificationRepository,
            IVesselRepository vesselRepository,
            IShippingAgentORepository shippingAgentORepository)
        {
            _unitOfWork = unitOfWork;
            _VesselVisitNotificationRepository = VesselVisitNotificationRepository;
            _vesselRepository = vesselRepository;
            _shippingAgentORepository = shippingAgentORepository;
        }

        // Get all VesselVisitNotifications
        public async Task<List<VesselVisitNotificationDto>> GetAllNotificationsAsync()
        {
            var vesselVisitNotifications = await _VesselVisitNotificationRepository.GetAllNotificationsAsync();
            return vesselVisitNotifications.Select(ToDto).ToList();
        }

        public async Task<VesselVisitNotificationDto> GetNotificationByIdAsync(VesselVisitNotificationId id)
        {
            var vesselVisitNotification = await _VesselVisitNotificationRepository.GetNotificationByIdAsync(id);
            return vesselVisitNotification == null ? null : ToDto(vesselVisitNotification);
        }

        // Get VesselVisitNotification by ID
        public async Task<List<VesselVisitNotificationDto>> GetByVesselIdAsync(Guid id)
        {
            var vesselVisitNotifications = await _VesselVisitNotificationRepository.GetNotificationByVesselIdAsync(id);

            return vesselVisitNotifications.Select(ToDto).ToList();
        }

        public async Task<List<VesselVisitNotificationDto>> GetByStatusAsync(string status)
        {
            var vesselVisitNotifications = await _VesselVisitNotificationRepository.GetByStatusAsync(status);

            return vesselVisitNotifications.Select(ToDto).ToList();
        }

        public async Task<List<VesselVisitNotificationDto>> GetBySubmittedByIdAsync(Guid submittedById)
        {
            var vesselVisitNotifications = await _VesselVisitNotificationRepository.GetBySubmittedByIdAsync(submittedById);

            return vesselVisitNotifications.Select(ToDto).ToList();
        }

        // Add a new VesselVisitNotification
        public async Task<VesselVisitNotificationDto> AddVesselVisitNotificationAsync(CreatingVesselVisitNotificationDto dto)
        {
            // Load existing Vessel from repository
            var vessel = await _vesselRepository.GetByIdAsync(new VesselId(dto.VesselId));
            if (vessel == null)
                throw new BusinessRuleValidationException("Invalid Vessel ID.");

            var agent = await _shippingAgentORepository.GetAgentByIdAsync(new ShippingAgentRepresentativeId(dto.SubmittedById));
            if (agent == null)
                throw new BusinessRuleValidationException("Invalid Shipping Agent Representative ID.");

            // Map CargoManifests (validate ISO 6346)
            var cargoManifests = dto.CargoManifests?
                .Select(c =>
                {
                    var containers = c.ContainerIdentifiers.Select(id =>
                    {
                        if (!System.Text.RegularExpressions.Regex.IsMatch(id, "^[A-Z]{4}\\d{7}$"))
                            throw new BusinessRuleValidationException($"Invalid container ID: {id}");
                        return new ContainerIdentifier(id);
                    }).ToList();

                    return new CargoManifest(c.ManifestType, containers);
                })
                .ToList() ?? new List<CargoManifest>();




            var crewMembers = dto.CrewMembers?
                .Select(c => new CrewMember(c.Name, c.CitizenId, c.Nationality))
                .ToList() ?? new List<CrewMember>();

            var vnn = new VesselVisitNotification(
                vessel,
                agent,
                dto.ETA,
                dto.ETD,
                cargoManifests,
                crewMembers
            );

            await _VesselVisitNotificationRepository.AddAsync(vnn);
            await _unitOfWork.CommitAsync();

            return ToDto(vnn);
        }

        public async Task<VesselVisitNotificationDto> UpdateVesselVisitNotificationAsync(UpdatingVesselVisitNotificationDto dto, Guid id)
        {
            var vnn = await _VesselVisitNotificationRepository.GetByIdAsync(new VesselVisitNotificationId(id));
            if (vnn == null)
                return null;


            vnn.UpdateVesselVisitNotification(
                dto.ETA,
                dto.ETD
            );


            if (dto.CargoManifests != null)
            {
                vnn.CargoManifests.Clear();
                foreach (var cm in dto.CargoManifests)
                {
                    var containers = cm.ContainerIdentifiers.Select(id => new ContainerIdentifier(id)).ToList();
                    vnn.CargoManifests.Add(new CargoManifest(cm.ManifestType, containers));
                }
            }

            if (dto.CrewMembers != null)
            {
                vnn.CrewMembers.Clear();
                foreach (var cm in dto.CrewMembers)
                {
                    vnn.CrewMembers.Add(new CrewMember(cm.Name, cm.CitizenId, cm.Nationality));
                }
            }

            await _unitOfWork.CommitAsync();
            return ToDto(vnn);
        }


        public async Task<VesselVisitNotificationDto> SubmitVesselVisitNotificationAsync(Guid id)
        {
            var vnn = await _VesselVisitNotificationRepository.GetNotificationByIdAsync(new VesselVisitNotificationId(id));

            if (vnn == null)
                throw new BusinessRuleValidationException("Vessel Visit Notification not found.");

            vnn.Submit();

            await _unitOfWork.CommitAsync();

            return ToDto(vnn);
        }

        public async Task<VesselVisitNotificationDto> ApproveVesselVisitNotificationAsync(Guid id)
        {
            var vnn = await _VesselVisitNotificationRepository.GetNotificationByIdAsync(new VesselVisitNotificationId(id));

            if (vnn == null)
                throw new BusinessRuleValidationException("Vessel Visit Notification not found.");

            vnn.Approve();

            await _unitOfWork.CommitAsync();

            return ToDto(vnn);
        }

        public async Task<VesselVisitNotificationDto> RejectVesselVisitNotificationAsync(Guid id)
        {
            var vnn = await _VesselVisitNotificationRepository.GetNotificationByIdAsync(new VesselVisitNotificationId(id));

            if (vnn == null)
                throw new BusinessRuleValidationException("Vessel Visit Notification not found.");

            vnn.Reject();

            await _unitOfWork.CommitAsync();

            return ToDto(vnn);
        }

        private VesselVisitNotificationDto ToDto(VesselVisitNotification VesselVisitNotification)
        {
            return new VesselVisitNotificationDto(
                VesselVisitNotification.Id.AsGuid(),
                VesselVisitNotification.Vessel.Id.AsGuid(),
                VesselVisitNotification.Vessel.VesselName,
                VesselVisitNotification.Vessel.IMO,
                VesselVisitNotification.SubmittedBy.Id.AsGuid(),
                VesselVisitNotification.SubmittedBy.Name.Value,
                VesselVisitNotification.Status.Value,
                VesselVisitNotification.ETA,
                VesselVisitNotification.ETD,
                VesselVisitNotification.CargoManifests
                    .Select(cm => new CargoManifestDto(
                    cm.ManifestType,
                    cm.Containers.Select(c => c.Value).ToList()  // Convert ContainerIdentifier -> string
                    ))
                    .ToList(),
                VesselVisitNotification.CrewMembers
                    .Select(cm => new CrewMemberDto(cm.Name, cm.CitizenId, cm.Nationality))
                    .ToList()
            );
        }

    }
}