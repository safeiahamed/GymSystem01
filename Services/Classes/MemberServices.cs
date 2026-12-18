using AutoMapper;
using GymSystem.Entities;
using GymSystem.Repositories.Classes;
using GymSystem.Repositories.Interfaces;
using GymSystem.Services.Interfaces;
using GymSystem.ViewModels.Member;

namespace GymSystem.Services.Classes
{
    public class MemberServices : IMemberServices
    {
        private readonly IMemberRepository memberRepo;
        private readonly IMapper mapper;
        private readonly IMemberShipRepository memberShipRepo;
        private readonly IAttachmentService attachmentService;

        //inject AutoMapper From the Container
        public MemberServices(IMemberRepository memberRepo,IMapper mapper ,IMemberShipRepository memberShipRepo,IAttachmentService attachmentService)
        {
            this.memberRepo = memberRepo;
            this.mapper = mapper;
            this.memberShipRepo = memberShipRepo;
            this.attachmentService = attachmentService;
        }

        
        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        {
            var members=await memberRepo.GetAllAsync(ct);
            var memberVM = mapper.Map<IEnumerable<MemberViewModel>>(members);
            return memberVM;
        }

        public async Task<MemberDetailsViewModel> GetMemberDeatailsAsync(int id, CancellationToken ct = default)
        {
            var member= await memberRepo.GetByIdAsync(id,ct);
            var memberVM = new MemberDetailsViewModel()
            {
                Id = member.Id,
                Name = member.Name,
                Email = member.Email,
                Phone = member.Phone,
                Gender = member.Gender.ToString(),
                DateOfBirth = member.DateOfBirth.ToString(),
                Address = $"{member.Address.BuildingNumber} - {member.Address.Street} - {member.Address.City}",
            };
            return memberVM;
        }

        public async Task<bool> AddAsync(CreateMemberViewModel createMember, CancellationToken ct = default)
        {
            if(await memberRepo.AnyAsync(M=>M.Email == createMember.Email))
            {
                return false;
            }
            if (await memberRepo.AnyAsync(M => M.Phone == createMember.Phone))
            {
                return false;
            }
            using var stream = createMember.PhotoFile.OpenReadStream();
            var photo = await attachmentService.UploadAsync(stream, createMember.PhotoFile.FileName, "MembersPhoto", ct);
            //Mapping from VM->Member
            var member = mapper.Map<Member>(createMember);
            member.Photo = photo;
            var result = await memberRepo.AddAsync(member) > 0;
            if (result == false)
            {
                attachmentService.Delete(member.Photo, "MembersPhoto");
            }
            return result;
        }

        public async Task<UpdateMemberViewModel> GetMemberToUpdateAsync(int id, CancellationToken ct = default)
        {
            var member = await memberRepo.GetFirstOrDefaultAsync(M => M.Id == id, ct);
            if (member is null) return null;
            var memberVM = mapper.Map<UpdateMemberViewModel>(member);
            return memberVM;
        }

        public async Task<bool> UpdateMemberAsync(int id, UpdateMemberViewModel updateMember, CancellationToken ct = default)
        {
            var member = await memberRepo.GetFirstOrDefaultAsync(M => M.Id == id, ct);
            if(member is null) return false;
            if(await memberRepo.AnyAsync(M=>M.Email==updateMember.Email &&M.Id!=id)) return false;
            if (await memberRepo.AnyAsync(M => M.Phone== updateMember.Phone && M.Id != id)) return false;

            mapper.Map(updateMember, member);
            return await memberRepo.UpdateAsync(ct) > 0;
        }

        public async Task<bool> DeleteMemberAsync(int id, CancellationToken ct = default)
        {
            var member = await memberRepo.GetFirstOrDefaultAsync(M => M.Id == id, ct);
            if(member is null) return false;

            //Business Rule: you cannot Delete Member Has MemberShip
            var flag = await memberShipRepo.AnyAsync(M => M.Id == id && M.EndDate > DateTime.Now, ct);
            if(flag) return false;
            var result = await memberRepo.DeleteAsync(member, ct) > 0;
            if(result && member.Photo is not null)
            {
                attachmentService.Delete(member.Photo, "MembersPhoto");
            }
            return result;
        }

        public async Task<string?> GetMemberPhotoAsync(int id, CancellationToken ct = default)
        {
            return await memberRepo.GetPhotoAsync(id, ct);
        }
    }
}
