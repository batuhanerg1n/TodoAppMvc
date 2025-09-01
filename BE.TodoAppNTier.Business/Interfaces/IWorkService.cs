using BE.TodoAppNTier.Common.ResponseObjects;
using BE.TodoAppNTier.Dtos.WorkDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE.TodoAppNTier.Business.Interfaces
{
    public interface IWorkService
    {
        Task<IResponse<List<WorkListDto>>> GetAll();
        
        Task <IResponse<WorkCreateDto>> Create(WorkCreateDto dto);
        Task<IResponse<IDto>> Find<IDto>(int id);
        Task<IResponse> Remove( int id);
        Task<IResponse<WorkUpdateDto>> Update(WorkUpdateDto dto);

    }
}
