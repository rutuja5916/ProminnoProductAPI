using ProminnoProductAPI.Business.DTOs.Seller;
using ProminnoProductAPI.Business.Interfaces;
using ProminnoProductAPI.Data.Entities;
using ProminnoProductAPI.Data.Repositories.Interfaces;

namespace ProminnoProductAPI.Business.Services
{
    public class SellerService : ISellerService
    {
        private readonly ISellerRepository _sellerRepository;

        public SellerService(ISellerRepository sellerRepository)
        {
            _sellerRepository = sellerRepository;
        }

        public async Task<SellerResponseDto> CreateSellerAsync(
            CreateSellerRequestDto request)
        {
            if (await _sellerRepository.EmailExistsAsync(request.Email))
            {
                throw new InvalidOperationException(
                    "A seller with this email already exists.");
            }

            if (request.SkillIds == null || request.SkillIds.Count == 0)
            {
                throw new ArgumentException(
                    "At least one skill is required.");
            }

            var skills = await _sellerRepository
                .GetSkillsByIdsAsync(request.SkillIds);

            if (skills.Count != request.SkillIds.Distinct().Count())
            {
                throw new ArgumentException(
                    "One or more selected skills are invalid.");
            }

            var seller = new Seller
            {
                Name = request.Name.Trim(),
                Email = request.Email.Trim().ToLower(),
                MobileNo = request.MobileNo.Trim(),
                Country = request.Country.Trim(),
                State = request.State.Trim(),
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(
                    request.Password)
            };

            foreach (var skill in skills)
            {
                seller.SellerSkills.Add(new SellerSkill
                {
                    Seller = seller,
                    SkillId = skill.Id
                });
            }

            await _sellerRepository.AddAsync(seller);
            await _sellerRepository.SaveChangesAsync();

            return new SellerResponseDto
            {
                Id = seller.Id,
                Name = seller.Name,
                Email = seller.Email,
                MobileNo = seller.MobileNo,
                Country = seller.Country,
                State = seller.State,
                Skills = skills
                    .Select(x => x.Name)
                    .ToList()
            };
        }

        public async Task<SellerListResponseDto> GetSellersAsync(
            int pageNumber,
            int pageSize)
        {
            if (pageNumber <= 0)
            {
                throw new ArgumentException(
                    "Page number must be greater than zero.");
            }

            if (pageSize <= 0)
            {
                throw new ArgumentException(
                    "Page size must be greater than zero.");
            }

            if (pageSize > 100)
            {
                pageSize = 100;
            }

            var result = await _sellerRepository.GetPagedAsync(
                pageNumber,
                pageSize);

            var sellers = result.Sellers
                .Select(seller => new SellerResponseDto
                {
                    Id = seller.Id,
                    Name = seller.Name,
                    Email = seller.Email,
                    MobileNo = seller.MobileNo,
                    Country = seller.Country,
                    State = seller.State,
                    Skills = seller.SellerSkills
                        .Select(x => x.Skill.Name)
                        .ToList()
                })
                .ToList();

            return new SellerListResponseDto
            {
                Sellers = sellers,
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalCount = result.TotalCount,
                TotalPages = (int)Math.Ceiling(
                    result.TotalCount / (double)pageSize)
            };
        }
    }
}