using ResumeMakerApi.Source.Dtos.Requests;
using ResumeMakerApi.Source.Dtos.Responses;
using ResumeMakerApi.Source.Mappers;
using ResumeMakerApi.Source.Repositories;
using System.Net;

namespace ResumeMakerApi.Source.Services;

public class UsersService(UsersRepository repository, UsersMapper mapper)
{
    public async Task<ActionResponseDto> Select(int userId)
    {
        throw new NotImplementedException();
    }

    public async Task<ActionResponseDto> Deselect(int userId)
    {
        throw new NotImplementedException();
    }

    public async Task<ActionResponseDto> Create(UserRequestDto requestDto)
    {
        var entity = mapper.MapRequestDtoToEntity(requestDto);
        var isCreated = await repository.Create(entity);
        var statusCode = isCreated ? HttpStatusCode.Created : HttpStatusCode.BadRequest;
        return new ActionResponseDto()
        {
            StatusCode = statusCode
        };
    }

    public async Task<PayloadResponseDto<List<UserResponseDto>>> ReadAll()
    {
        var entities = await repository.ReadAll();
        var payload = entities.Select(mapper.MapEntityToResponseDto).ToList();
        return new PayloadResponseDto<List<UserResponseDto>>()
        {
            StatusCode = HttpStatusCode.OK,
            Payload = payload
        };
    }

    public async Task<PayloadResponseDto<UserResponseDto>> ReadById(int userId)
    {
        var entity = await repository.ReadById(userId);
        return new PayloadResponseDto<UserResponseDto>()
        {
            StatusCode = HttpStatusCode.OK,
            Payload = mapper.MapEntityToResponseDto(entity)
        };
    }

    public async Task<ActionResponseDto> Update(int userId, UserRequestDto requestDto)
    {
        throw new NotImplementedException();
    }

    public async Task<ActionResponseDto> Delete(int userId)
    {
        var isDeleted = await repository.Delete(userId);
        if (isDeleted)
        {
            return new ActionResponseDto()
            {
                StatusCode = HttpStatusCode.OK
            };
        }
        return new ActionResponseDto()
        {
            StatusCode = HttpStatusCode.BadRequest
        };
    }

    public async Task<ActionResponseDto> MoveUp(int userId)
    {
        throw new NotImplementedException();
    }

    public async Task<ActionResponseDto> MoveDown(int userId)
    {
        throw new NotImplementedException();
    }
}
