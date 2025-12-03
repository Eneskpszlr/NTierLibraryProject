using AutoMapper;
using Project.Bll.Dtos;
using Project.Bll.Managers.Abstracts;
using Project.Dal.Repositories.Abstracts;
using Project.Entities.Models;

namespace Project.Bll.Managers.Concretes
{
    public class BookManager(IBookRepository repository, IMapper mapper) : BaseManager<BookDto, Book>(repository, mapper), IBookManager
    {
        private readonly IBookRepository _repository = repository;
    }
}
