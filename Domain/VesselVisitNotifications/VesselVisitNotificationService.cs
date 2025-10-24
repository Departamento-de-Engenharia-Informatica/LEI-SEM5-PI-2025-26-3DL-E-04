using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DDDSample1.Domain.Shared;
using PortManagement.Domain.Vessels;
using PortManagement.Domain.ShippingAgentOrganization;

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
            var vesselVisitNotifications = await _VesselVisitNotificationRepository.GetByVesselIdAsync(id);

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
        public async Task<VesselVisitNotificationDto> AddVesselVisitNotificationAsync(CreateVesselVisitNotificationDto dto)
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
                    if (!System.Text.RegularExpressions.Regex.IsMatch(c.ContainerId, "^[A-Z]{4}\\d{7}$"))
                        throw new BusinessRuleValidationException($"Invalid container ID: {c.ContainerId}");
                    return new CargoManifest(c.ContainerId, c.OperationType);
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

            Vessel vessel = null;
            if (dto.VesselId.HasValue)
            {
                vessel = await _vesselRepository.GetByIdAsync(new VesselId(dto.VesselId.Value));
                if (vessel == null)
                    throw new BusinessRuleValidationException("Invalid Vessel ID.");
            }

            ShippingAgentRepresentative agent = null;
            if (dto.SubmittedById.HasValue)
            {
                agent = await _shippingAgentORepository.GetByIdAsync(new ShippingAgentRepresentativeId(dto.SubmittedById.Value));
                if (agent == null)
                    throw new BusinessRuleValidationException("Invalid Shipping Agent Representative ID.");
            }

            vnn.UpdateVesselVisitNotification(
                vessel,
                agent,
                dto.ETA,
                dto.ETD
            );


            if (dto.CargoManifests != null)
            {
                vnn.CargoManifests.Clear();
                foreach (var cm in dto.CargoManifests)
                {
                    var containers = cm.ContainerIds.Select(id => new ContainerIdentifier(id)).ToList();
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
            return new VesselVisitNotificationDto
            {
                Id = VesselVisitNotification.Id.AsGuid(),
                VesselId = VesselVisitNotification.Vessel.Id.AsGuid(),
                VesselName = VesselVisitNotification.Vessel.VesselName,
                VesselIMO = VesselVisitNotification.Vessel.IMO,
                SubmittedById = VesselVisitNotification.SubmittedBy.Id.AsGuid(),
                SubmittedByName = VesselVisitNotification.SubmittedBy.Name.Value,
                Status = VesselVisitNotification.Status.Value,
                ETA = VesselVisitNotification.ETA,
                ETD = VesselVisitNotification.ETD,
                CrewMembers = VesselVisitNotification.CrewMembers.Select(cm => new CrewMemberDto
                {
                    Name = cm.Name.Value,
                    CitizenId = cm.CitizenId.Value,
                    Nationality = cm.Nationality.Value
                }).ToList(),
                CargoManifests = VesselVisitNotification.CargoManifests.Select(cm => new CargoManifestDto
                {
                    ManifestType = cm.ManifestType,
                    ContainerIds = cm.Containers.Select(c => c.Value).ToList()
                }).ToList()
            };
        }

    }
}