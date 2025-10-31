using CMS.Repository.Entities;
using CMS.Service.DTOs.Authentication;
using Riok.Mapperly.Abstractions;
namespace Service.Common.Mappings;

[Mapper(AllowNullPropertyAssignment = false, UseDeepCloning = true, RequiredMappingStrategy = RequiredMappingStrategy.None)]
public partial class MapperlyMapper
{

    #region 

    [MapProperty(nameof(RegistrationDTO.ConfirmPassword), nameof(User.PasswordHash))]
    public static partial User MapRegistrationDTOToUser(RegistrationDTO source);

    #endregion

    #region Generic Methods

    public static partial TDestination Map<TSource, TDestination>(TSource source);

    public static partial IEnumerable<TDestination> Map<TSource, TDestination>(IEnumerable<TSource> sourceCollection);

    #endregion Generic Methods

}