
using ASP_NET_21._TaskFlow_CQRS.Application.DTOs;
using ASP_NET_21._TaskFlow_CQRS.Application.Repositories;
using AutoMapper;
using MediatR;

namespace ASP_NET_21._TaskFlow_CQRS.Application.Features.Projects.Queries;

class GetAllTasksQueryHandler : IRequestHandler<GetAllTasksQuery, IEnumerable<TaskItemResponseDto>>
{
    private readonly ITaskItemRepository _taskItemRepository;
    private readonly IMapper _mapper;

    public GetAllTasksQueryHandler(ITaskItemRepository taskItemRepository, IMapper mapper)
    {
        _taskItemRepository = taskItemRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<TaskItemResponseDto>> Handle(GetAllTasksQuery request, CancellationToken cancellationToken)
    {
        var TaskItem = await _taskItemRepository.GetByProjectIdAsync(request.ProjectId);
        return _mapper.Map<IEnumerable<TaskItemResponseDto>>(TaskItem);
    }
}
