using Mapster;
using MapsterMapper;
using SchoolPlatform.Application.DTOS.SchoolDTOs;
using SchoolPlatform.Application.Interfaces;
using SchoolPlatform.Domain.Entities;
using SchoolPlatform.Domain.Exceptions;
using SchoolPlatform.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolPlatform.Application.Services
{
    public class SchoolService : ISchoolService
    {

        private readonly ISchoolRepository  _repo;
        private readonly IMapper _mapper;

        public SchoolService(
            ISchoolRepository repo,
            IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }


        public async Task<SchoolResponseDto?> AddSchoolAsync(SchoolRequestCreateDto dto)
        {
            var school = _mapper.Map<School>(dto);
             await _repo.AddAsync(school);
            return _mapper.Map<SchoolResponseDto>(school);


        }

        public async Task<SchoolResponseDto?> GetAsync(Guid id)
        {
            var schoolId = await _repo.FindIdAsync(id) ?? throw new BusinessException("escola com id informado não existe");
            return _mapper.Map<SchoolResponseDto>(schoolId);
        }

        public async Task<List<SchoolResponseDto>> GetListAsync()
        {
            return _mapper.Map<List<SchoolResponseDto>>(await _repo.ListAsync());
        }

        public async Task RemoveAsync(Guid id)
        {
            var school = await _repo.FindIdAsync(id) ?? throw new NotFoundException("escola com id informado não existe");
            await _repo.DeleteAsync(school);

        }

        public async Task<SchoolResponseDto?> UpdateAsync(Guid id, SchoolRequestUpdateDto dto)
        {
            var school = await _repo.FindIdAsync(id) ?? throw new BusinessException("EScola com id informado não encontrado");
            if (school is null)
                return null;

              return _mapper.Map<SchoolResponseDto>(await _repo.PatchAsync(school));
        }
    }
}
