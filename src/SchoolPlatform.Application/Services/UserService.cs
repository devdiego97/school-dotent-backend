using MapsterMapper;
using SchoolPlatform.Application.DTOS.UserDTOs;
using SchoolPlatform.Application.Interfaces;
using SchoolPlatform.Domain.Entities;
using SchoolPlatform.Domain.Exceptions;
using SchoolPlatform.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolPlatform.Application.Services
{
    public class UserService : IUserService
    {

        private readonly IUserRepository _repo;
        private readonly IMapper _mapper;


        public UserService(
            IUserRepository repo,
            IMapper mapper
         )
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task<CreateUserResponseDto?> AddUserAsync(CreateUserRequestDto dto)
        {
            var user = _mapper.Map<User>(dto);
            await _repo.AddAsync(user);
            return _mapper.Map<CreateUserResponseDto>(user);
        }

        public async Task DeleteUserAsync(Guid id)
        {

            var user = await _repo.FindIdAsync(id) ?? throw new NotFoundException("usuario com id informado não existe");
            await _repo.DeleteAsync(user);

        }

        public async Task<List<CreateUserResponseDto>> GetListAsync()
        {
            var list = await _repo.ListAsync();
            var data = _mapper.Map<List<CreateUserResponseDto>>(list);
            return data;
        }

        public async Task<CreateUserResponseDto?> getUserIdAsync(Guid id)
        {
            var user = await _repo.FindIdAsync(id) ?? throw new NotFoundException("usuario com id informado não existe");
            return user != null ? _mapper.Map<CreateUserResponseDto>(user) : null;
        }
    }
}
