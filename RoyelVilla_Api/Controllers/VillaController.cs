using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RoyelVilla_Api.Data;
using RoyelVilla_Api.Models;
using RoyelVilla_Api.Models.DTO;
using System.Collections;

namespace RoyelVilla_Api.Controllers
{
    [Route("api/villa")]
    [ApiController]
    public class VillaController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        private readonly IMapper _mapper;
        public VillaController(ApplicationDbContext db, IMapper mapper)
        {
            _db = db;
            _mapper = mapper;
        }

        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<VillaDTO>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<object>>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<IEnumerable<VillaDTO>>>> GetVilla()
        {
            var villas = await _db.Villa.ToListAsync();
            var response = ApiResponse<IEnumerable<VillaDTO>>.OK(_mapper.Map<IEnumerable<VillaDTO>>(villas), "Villas retrieved successfully.");
            return Ok(response);
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<VillaDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<object>>), StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<object>>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<object>>), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ApiResponse<VillaDTO>>> GetVillaById(int id)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest(ApiResponse<object>.BadRequest("Id must be greater than zero."));
                }

                var villa = await _db.Villa.FirstOrDefaultAsync(v => v.Id == id);

                if (villa == null)
                {
                    return NotFound(ApiResponse<object>.NotFound("Villa not found."));
                }

                return Ok(ApiResponse<VillaDTO>.OK(_mapper.Map<VillaDTO>(villa), "Villa retrieved successfully."));

            }
            catch (Exception)
            {

                var errorResponse = ApiResponse<VillaDTO>.InternalServerError("An unexpected error occurred. Please try again later.");
                return StatusCode(StatusCodes.Status500InternalServerError, errorResponse);
            }
        }

        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<VillaDTO>>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<object>>), StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<object>>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<object>>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<object>>), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ApiResponse<VillaDTO>>> CreateVilla([FromBody] VillaCreateDTO villaDTO)
        {
            try
            {
                if (villaDTO == null)
                {
                    return BadRequest(ApiResponse<VillaDTO>.BadRequest("Villa data is required."));
                }

                var existingVilla = await _db.Villa.FirstOrDefaultAsync(v => v.Name.ToLower() == villaDTO.Name.ToLower());
                if (existingVilla != null)
                {
                    return Conflict(ApiResponse<VillaDTO>.Conflict("Villa with the same name already exists."));
                }

                var villa = _mapper.Map<Villa>(villaDTO);

                await _db.Villa.AddAsync(villa);
                await _db.SaveChangesAsync();

                var response = ApiResponse<VillaDTO>.Created(_mapper.Map<VillaDTO>(villa), "Villa created successfully.");
                return CreatedAtAction(nameof(GetVillaById), new { id = villa.Id }, response);

            }
            catch (Exception)
            {
                var errorResponse = ApiResponse<VillaDTO>.InternalServerError("An unexpected error occurred. Please try again later.");
                return StatusCode(StatusCodes.Status500InternalServerError, errorResponse);
            }
        }
                        

        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<VillaDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<object>>), StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<object>>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<object>>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<object>>), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ApiResponse<VillaDTO>>> UpdateVilla(int id, [FromBody] VillaUpdateDTO villaDTO)
        {
            try
            {
                if (villaDTO == null)
                {
                    return BadRequest(ApiResponse<VillaDTO>.BadRequest("Villa data is required."));
                }

                if (id != villaDTO.Id)
                {
                    return BadRequest(ApiResponse<VillaDTO>.BadRequest("Request id does not match Villa id."));
                }

                var existingVilla = await _db.Villa.FirstOrDefaultAsync(v => v.Id == id);

                if (existingVilla == null)
                {
                    return NotFound(ApiResponse<object>.NotFound("Villa not found."));
                }

                var duplicateVilla = await _db.Villa.FirstOrDefaultAsync(v => v.Name.ToLower() == villaDTO.Name.ToLower() && v.Id != id);

                if (duplicateVilla != null)
                {
                    return Conflict(ApiResponse<VillaDTO>.Conflict("Villa with the same name already exists."));
                }

                _mapper.Map(villaDTO, existingVilla);
                existingVilla.UpdatedDate = DateTime.Now;

                await _db.SaveChangesAsync();

                var response = ApiResponse<VillaDTO>.OK(_mapper.Map<VillaDTO>(existingVilla), "Villa updated successfully.");
                return Ok(response);

            }
            catch (Exception)
            {

                var errorResponse = ApiResponse<VillaDTO>.InternalServerError("An unexpected error occurred. Please try again later.");
                return StatusCode(StatusCodes.Status500InternalServerError, errorResponse);
            }
        }


        [HttpDelete("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<VillaDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<object>>), StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<object>>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<object>>), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ApiResponse<VillaDTO>>> DeleteVilla(int id)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest(ApiResponse<object>.BadRequest("Id must be greater than zero."));
                }

                var existingVilla = await _db.Villa.FirstOrDefaultAsync(v => v.Id == id);

                if (existingVilla == null)
                {
                    return NotFound(ApiResponse<object>.NotFound("Villa not found."));
                }

                _db.Villa.Remove(existingVilla);

                await _db.SaveChangesAsync();

                return Ok(ApiResponse<object>.OK(null, "Villa deleted successfully."));

            }
            catch (Exception)
            {

                var errorResponse = ApiResponse<VillaDTO>.InternalServerError("An unexpected error occurred. Please try again later.");
                return StatusCode(StatusCodes.Status500InternalServerError, errorResponse);
            }
        }

    }
}