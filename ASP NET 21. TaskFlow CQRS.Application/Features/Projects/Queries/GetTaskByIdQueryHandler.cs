using ASP_NET_21._TaskFlow_CQRS.Application.DTOs;
using ASP_NET_21._TaskFlow_CQRS.Application.Repositories;
using AutoMapper;
using MediatR;

namespace ASP_NET_21._TaskFlow_CQRS.Application.Features.Projects.Queries;

class GetTaskByIdQueryHandler : IRequestHandler<GetTaskByIdQuery, TaskItemResponseDto>
{
    private readonly ITaskItemRepository _taskItemRepository;
    private readonly IMapper _mapper;
    public GetTaskByIdQueryHandler(ITaskItemRepository taskItemRepository, IMapper mapper)
    {
        _taskItemRepository = taskItemRepository;
        _mapper = mapper;
    }
    public async Task<TaskItemResponseDto> Handle(GetTaskByIdQuery request, CancellationToken cancellationToken)
    {
        var taskItem = await _taskItemRepository.GetByIdWithProjectAsync(request.id);
        return taskItem is null ? null! : _mapper.Map<TaskItemResponseDto>(taskItem);
    }
}
