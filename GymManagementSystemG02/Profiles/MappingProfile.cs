using AutoMapper;
using GymManagementSystemG02.Entities;
using GymManagementSystemG02.ViewModels;

namespace GymManagementSystemG02.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            MapPlan();
            MapMember();
            MapTrainer();
        }

        private void MapPlan()
        {
            // Same names -> AutoMapper copies them, no configuration needed
            CreateMap<Plan, PlanViewModel>();

            CreateMap<Plan, UpdatePlanViewModel>();

            // Name is read-only on the form, so it is never copied back
            CreateMap<UpdatePlanViewModel, Plan>()
                .ForMember(dest => dest.Name, opt => opt.Ignore());
        }

        private void MapMember()
        {
            // Index: Gender (enum) -> string by name, the rest by name
            CreateMap<Member, MemberViewModel>();

            // Details: one string for the address, formatted dates, current membership
            CreateMap<Member, MemberDetailsViewModel>()
                .ForMember(dest => dest.DateOfBirth, opt => opt.MapFrom(src => src.DateOfBirth.ToString("d")))
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => src.Address.BuildingNumber + " - " + src.Address.City + " - " + src.Address.Country))
                .ForMember(dest => dest.PlanName, opt => opt.MapFrom(src => CurrentMembership(src.Memberships) == null ? null : CurrentMembership(src.Memberships)!.Plan.Name))
                .ForMember(dest => dest.MembershipStatus, opt => opt.MapFrom(src => CurrentMembership(src.Memberships) == null ? null : (CurrentMembership(src.Memberships)!.StartDate <= DateTime.Now ? "Active" : "Upcoming")))
                .ForMember(dest => dest.MembershipStartDate, opt => opt.MapFrom(src => CurrentMembership(src.Memberships) == null ? null : CurrentMembership(src.Memberships)!.StartDate.ToString("d")))
                .ForMember(dest => dest.MembershipEndDate, opt => opt.MapFrom(src => CurrentMembership(src.Memberships) == null ? null : CurrentMembership(src.Memberships)!.EndDate.ToString("d")));

            // Create: flat form -> entity with an Address, DateOnly -> DateTime for the column
            CreateMap<CreateMemberViewModel, Member>()
                .ForMember(dest => dest.DateOfBirth, opt => opt.MapFrom(src => src.DateOfBirth.ToDateTime(TimeOnly.MinValue)))
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => new Address
                {
                    BuildingNumber = src.BuildingNumber,
                    Street = src.Street,
                    Country = src.Country,
                    City = src.City
                }));

            // Edit GET: Address.BuildingNumber -> BuildingNumber (flattening by name)
            CreateMap<Member, MemberToUpdateViewModel>();

            // Edit POST: copied ONTO the loaded member, so Name/DateOfBirth/Gender/CreatedAt stay as they were.
            // AfterMap writes the address values into the Address object the loaded member already has.
            CreateMap<MemberToUpdateViewModel, Member>()
                .ForMember(dest => dest.Name, opt => opt.Ignore())
                .ForMember(dest => dest.Photo, opt => opt.Ignore())
                .ForMember(dest => dest.Address, opt => opt.Ignore())
                .AfterMap((src, dest) =>
                {
                    dest.Address ??= new Address();
                    dest.Address.BuildingNumber = src.BuildingNumber;
                    dest.Address.Street = src.Street;
                    dest.Address.City = src.City;
                    dest.Address.Country = src.Country;
                });
        }

        private void MapTrainer()
        {
            CreateMap<Trainer, TrainerViewModel>()
                .ForMember(dest => dest.DateOfBirth, opt => opt.MapFrom(src => src.DateOfBirth.ToString("d")))
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => src.Address.BuildingNumber + " - " + src.Address.Street + " - " + src.Address.City));

            CreateMap<CreateTrainerViewModel, Trainer>()
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => new Address
                {
                    BuildingNumber = src.BuildingNumber,
                    Street = src.Street,
                    City = src.City
                }));

            CreateMap<Trainer, TrainerToUpdateViewModel>();

            CreateMap<TrainerToUpdateViewModel, Trainer>()
                .ForMember(dest => dest.Name, opt => opt.Ignore())
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => new Address
                {
                    BuildingNumber = src.BuildingNumber,
                    Street = src.Street,
                    City = src.City
                }));
        }

        // The membership that has not ended yet (earliest first): Active now, or Upcoming
        private static Membership? CurrentMembership(IEnumerable<Membership> memberships)
            => memberships.Where(M => M.EndDate > DateTime.Now).OrderBy(M => M.StartDate).FirstOrDefault();
    }
}
