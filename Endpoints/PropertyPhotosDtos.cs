namespace Api.Endpoints;

public record PropertyPhotoResponse(
    Guid Id,
    Guid PropertyId,
    string FilePath
);