namespace mrp.Backend.Services;

using mrp.Backend.Repositories;
using mrp.Backend.Models;
using mrp.Backend.Exceptions;
public class MediaService
{
    public MediaService(IMediaRepository mediaRepository)
    {
        _mediaRepository = mediaRepository;
    }
    private readonly IMediaRepository _mediaRepository;
    
    //hier werden ForbiddenException und NotFoundException geworfen

}