using AutoMapper;
using BE.TodoApp.NTier.Entities.Domains;
using BE.TodoAppNTier.Business.Extensions;
using BE.TodoAppNTier.Business.Interfaces;
using BE.TodoAppNTier.Common.ResponseObjects;
using BE.TodoAppNTier.DataAccess.UnitOfWork;
using BE.TodoAppNTier.Dtos.Interfaces;
using BE.TodoAppNTier.Dtos.WorkDtos;
using FluentValidation;
using FluentValidation.Results;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace BE.TodoAppNTier.Business.Services
{
    public class WorkService : IWorkService
    {
        private readonly IUow _uow;
        private readonly IMapper _mapper;
        private readonly IValidator<WorkCreateDto> _createDtoValidator;
        private readonly IValidator<WorkUpdateDto> _updateDtoValidator;
        public WorkService(IUow uow, IMapper mapper, IValidator<WorkCreateDto> createDtoValidator, IValidator<WorkUpdateDto> updateDtoValidator)
        {
            _uow = uow;
            _mapper = mapper;
            _createDtoValidator = createDtoValidator;
            _updateDtoValidator = updateDtoValidator;
        }

        public async Task<IResponse<WorkCreateDto>> Create(WorkCreateDto dto)
        {
            var validationResult = _createDtoValidator.Validate(dto);

            if (validationResult.IsValid)
            {
                await _uow.GetRepository<Work>().Create(_mapper.Map<Work>(dto));
                await _uow.SaveChanges();
                return new Response<WorkCreateDto>(ResponseType.Success, dto);
            }
            else
            {
                
                return new Response<WorkCreateDto>(ResponseType.ValidationErrors, dto, validationResult.ConvetToCustomValidationError ());
            }
        }

        public async Task<IResponse<List<WorkListDto>>> GetAll()
        {

            var data = _mapper.Map<List<WorkListDto>>(await _uow.GetRepository<Work>().GetAll());
            return new Response<List<WorkListDto>>(ResponseType.Success, data);

        }

        public async Task<IResponse<IDto>> Find<IDto>(int id)
        {
            var data = _mapper.Map<IDto>(await _uow.GetRepository<Work>().GetByFilter(x => x.Id == id));
            if (data == null)
            {
                return new Response<IDto>(ResponseType.NotFound, $"{id} ye ait data bulunamadı.");
            }
            return new Response<IDto>(ResponseType.Success, data);


        }



        public async Task<IResponse> Remove(int id)
        {
            var removedEntity = await _uow.GetRepository<Work>().GetByFilter(x => x.Id == id);
            if (removedEntity != null)
            {
                _uow.GetRepository<Work>().Remove(removedEntity);
                await _uow.SaveChanges();
                return new Response<IDto>(ResponseType.Success, $"{id} numaralı iş başarıyla silindi.");
            }
            return new Response(ResponseType.NotFound, $"{id} numaralı iş bulunamadı.");


        }

        public async Task<IResponse<WorkUpdateDto>> Update(WorkUpdateDto dto)
        {
            var updateResult = _updateDtoValidator.Validate(dto);
            if ((updateResult.IsValid))
            {
                var updatedEntity = await _uow.GetRepository<Work>().Find(dto.Id);
                if (updatedEntity != null)
                {
                    _uow.GetRepository<Work>().Update(_mapper.Map<Work>(dto), updatedEntity);
                    await _uow.SaveChanges();
                    return new Response<WorkUpdateDto>(ResponseType.Success, dto);
                }
                return new Response<WorkUpdateDto>(ResponseType.NotFound, $"{dto.Id} numaralı data bulunamadı.");


            }
            else
            {
                List<CustomValidationError> errors = new();
               
                return new Response<WorkUpdateDto>(ResponseType.ValidationErrors, dto, updateResult.ConvetToCustomValidationError());

            }

        }
    }
}
