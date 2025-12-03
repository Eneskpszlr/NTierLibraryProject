using AutoMapper;
using Project.Bll.Dtos;
using Project.Bll.Managers.Abstracts;
using Project.Dal.Repositories.Abstracts;
using Project.Entities.Models;

namespace Project.Bll.Managers.Concretes
{
    public class TagManager(ITagRepository repository, IMapper mapper) : BaseManager<TagDto, Tag>(repository, mapper), ITagManager
    {
        private readonly ITagRepository _repository = repository;
    }
}
