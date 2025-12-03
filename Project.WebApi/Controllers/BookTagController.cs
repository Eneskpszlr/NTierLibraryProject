using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Project.Bll.Dtos;
using Project.Bll.Managers.Abstracts;
using Project.Contracts.Models.RequestModels.BookTags;
using Project.Contracts.Models.ResponseModels.BookTags;

namespace Project.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookTagController : ControllerBase
    {
        private readonly IBookTagManager _bookTagManager;
        private readonly IMapper _mapper;

        public BookTagController(IBookTagManager bookTagManager, IMapper mapper)
        {
            _bookTagManager = bookTagManager;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> CategoriesList()
        {
            List<BookTagDto> values = await _bookTagManager.GetAllAsync();
            List<BookTagResponseModel> responseModel = _mapper.Map<List<BookTagResponseModel>>(values);
            return Ok(responseModel);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetBookTag(int id)
        {
            BookTagDto value = await _bookTagManager.GetByIdAsync(id);
            return Ok(_mapper.Map<BookTagResponseModel>(value));
        }

        [HttpPost]
        public async Task<IActionResult> CreateBookTag(CreateBookTagRequestModel model)
        {
            BookTagDto bookTag = _mapper.Map<BookTagDto>(model);
            await _bookTagManager.CreateAsync(bookTag);
            return Ok("Veri ekleme basarılıdır");
        }

        [HttpPut]
        public async Task<IActionResult> UpdateBookTag(UpdateBookTagRequestModel model)
        {
            BookTagDto bookTag = _mapper.Map<BookTagDto>(model);
            await _bookTagManager.UpdateAsync(bookTag);
            return Ok("Veri güncelleme basarılıdır");
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PacifyBookTag(int id)
        {
            string mesaj = await _bookTagManager.SoftDeleteAsync(id);
            return Ok(mesaj);
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteBookTag(int id)
        {
            string mesaj = await _bookTagManager.HardDeleteAsync(id);
            return Ok(mesaj);
        }
    }
}
