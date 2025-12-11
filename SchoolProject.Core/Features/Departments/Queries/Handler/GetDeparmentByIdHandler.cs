using AutoMapper;
using MediatR;
using SchoolProject.Core.Base;
using SchoolProject.Core.Features.Departments.Queries.Models;
using SchoolProject.Core.Features.Departments.Queries.Results;
using SchoolProject.Service.Abstracts;

namespace SchoolProject.Core.Features.Departments.Queries.Handler
{
    public class GetDeparmentByIdHandler(IDepartmentService departmentService, IMapper mapper) : ResponseHandler, IRequestHandler<GetDepartmnetByIdQuery, Response<GetDeparmentByIdResponse>>
    {
        private readonly IDepartmentService _departmentService = departmentService;
        private readonly IMapper _mapper = mapper;

        public async Task<Response<GetDeparmentByIdResponse>> Handle(GetDepartmnetByIdQuery request, CancellationToken cancellationToken)
        {
            var response = await _departmentService.GetDepartmentById(request.Id);

            if (response is null)
                return NotFound<GetDeparmentByIdResponse>();


            var mapped = _mapper.Map<GetDeparmentByIdResponse>(response);


            return Success(mapped);
        }
    }
}
