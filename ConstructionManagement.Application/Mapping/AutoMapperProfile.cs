using AutoMapper;
using ConstructionManagement.Application.DTOs;
using ConstructionManagement.Domain.Entities;

namespace ConstructionManagement.Application.Mapping;

/// <summary>
/// AutoMapper profile for all entity mappings
/// </summary>
public class AutoMapperProfile : Profile
{
    public AutoMapperProfile()
    {
        // User mappings
        CreateMap<User, UserResponseDto>();
        CreateMap<CreateUserDto, User>();
        CreateMap<UpdateUserDto, User>();

        // ConstructionSite mappings
        CreateMap<ConstructionSite, ConstructionSiteResponseDto>();
        CreateMap<CreateConstructionSiteDto, ConstructionSite>();
        CreateMap<UpdateConstructionSiteDto, ConstructionSite>();

        // Unit mappings
        CreateMap<Unit, UnitResponseDto>();
        CreateMap<CreateUnitDto, Unit>();
        CreateMap<UpdateUnitDto, Unit>();

        // Material mappings
        CreateMap<Material, MaterialResponseDto>();
        CreateMap<CreateMaterialDto, Material>();
        CreateMap<UpdateMaterialDto, Material>();

        // Vendor mappings
        CreateMap<Vendor, VendorResponseDto>();
        CreateMap<CreateVendorDto, Vendor>();
        CreateMap<UpdateVendorDto, Vendor>();

        // WorkType mappings
        CreateMap<WorkType, WorkTypeResponseDto>();
        CreateMap<CreateWorkTypeRequest, WorkType>()
            .ForMember(dest => dest.WorkTypeID, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedByUserID, opt => opt.Ignore())
            .ForMember(dest => dest.ModifiedByUserID, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedDate, opt => opt.Ignore())
            .ForMember(dest => dest.ModifiedDate, opt => opt.Ignore());
        CreateMap<UpdateWorkTypeDto, WorkType>();

        // MaterialReceipt mappings
        CreateMap<MaterialReceipt, MaterialReceiptResponseDto>();
        CreateMap<CreateMaterialReceiptDto, MaterialReceipt>();
        CreateMap<UpdateMaterialReceiptDto, MaterialReceipt>();
        CreateMap<ApproveMaterialReceiptDto, MaterialReceipt>();

        // MaterialTransfer mappings
        CreateMap<MaterialTransfer, MaterialTransferResponseDto>();
        CreateMap<CreateMaterialTransferDto, MaterialTransfer>();
        CreateMap<UpdateMaterialTransferDto, MaterialTransfer>();
        CreateMap<ApproveMaterialTransferDto, MaterialTransfer>();

        // MaterialConsumption mappings
        CreateMap<MaterialConsumption, MaterialConsumptionResponseDto>();
        CreateMap<CreateMaterialConsumptionDto, MaterialConsumption>();
        CreateMap<UpdateMaterialConsumptionDto, MaterialConsumption>();
        CreateMap<ApproveMaterialConsumptionDto, MaterialConsumption>();

        // VendorPayment mappings
        CreateMap<VendorPayment, VendorPaymentResponseDto>();
        CreateMap<CreateVendorPaymentDto, VendorPayment>();
        CreateMap<UpdateVendorPaymentDto, VendorPayment>();
        CreateMap<ApproveVendorPaymentDto, VendorPayment>();

        // ICJ mappings
        CreateMap<ICJ, ICJResponseDto>();

        // Attachment mappings
        CreateMap<Attachment, AttachmentResponseDto>();

        // UserWiseConstructionSite mappings
        CreateMap<UserWiseConstructionSite, UserWiseConstructionSiteResponseDto>();
    }
}
