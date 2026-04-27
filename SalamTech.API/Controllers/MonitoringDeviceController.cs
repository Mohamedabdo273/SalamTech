using AutoMapper;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Helper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using SalamTech.BLL;
using SalamTech.BLL.BaseReponse;
using SalamTech.DTO;
using SixLabors.ImageSharp;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace SalamTech.API.Controllers
{
    //[Authorize]
    [Route("api/{culture}/[controller]")]
    [ApiController]
    public class MonitoringDeviceController : ControllerBase
    {
        private readonly IMonitoringDeviceBLL _bll;
        private readonly IMapper _mapper;
        private readonly IConfiguration _configuration;

        public MonitoringDeviceController(IMonitoringDeviceBLL bll, IMapper mapper, IConfiguration configuration)
        {
            _bll = bll;
            _mapper = mapper;
            _configuration = configuration;
        }

        [Route("[action]")]
        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<IResponse<List<GetMonitoringDeviceDto>>>> GetAll([FromRoute] string culture)
        {
            var result = await _bll.GetAll(culture);
            if (result.Success)
            {
                return Ok(result);
            }
            else
            {
                return BadRequest(result);
            }
        }

        [Route("[action]/{id}")]
        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<IResponse<GetMonitoringDeviceDto>>> GetById(int id, [FromRoute] string culture)
        {
            var result = await _bll.GetById(id, culture);
            if (result.Success)
            {
                return Ok(result);
            }
            else
            {
                return BadRequest(result);
            }
        }

        [Route("[action]/{levelId}")]
        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<IResponse<List<GetMonitoringDeviceDto>>>> GetByLevelId(int levelId, [FromRoute] string culture)
        {
            var result = await _bll.GetByLevelId(levelId, culture);
            if (result.Success)
            {
                return Ok(result);
            }
            else
            {
                return BadRequest(result);
            }
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<IResponse<GetMonitoringDeviceDto>>> Create([FromForm] CreateMonitoringDeviceDto createDto, IFormFile image)
        {
            if (image == null)
                return BadRequest(new BaseResponse { Message = "Image is required.", MessageCode = StatusCodes.Status400BadRequest });

            var reSizeImage = new ReSizeImage();
            var imageValidation = reSizeImage.CheckImageSizeExtension(image.FileName, image.Length);
            if (imageValidation != null)
                return BadRequest(new BaseResponse { Message = imageValidation, MessageCode = StatusCodes.Status406NotAcceptable });

            var imageResize = reSizeImage.ResizeImage(Image.Load(image.OpenReadStream()), 700, 700);
            var dbPath = await UploadImageToBlobAsync(imageResize, "Images/MonitoringDevices");
            if (string.IsNullOrWhiteSpace(dbPath))
                return StatusCode(StatusCodes.Status500InternalServerError, new BaseResponse { Message = "Failed to upload image.", MessageCode = StatusCodes.Status500InternalServerError });

            var result = await _bll.Create(createDto, dbPath);
            if (result.Success)
                return Ok(result);
            else
                return BadRequest(result);
        }

        [Route("[action]/{id}")]
        [HttpPut]
        public async Task<ActionResult<IResponse<GetMonitoringDeviceDto>>> Update(int id, [FromForm] CreateMonitoringDeviceDto updateDto, IFormFile image)
        {
            string dbPath = null;
            if (image != null)
            {
                var reSizeImage = new ReSizeImage();
                var imageValidation = reSizeImage.CheckImageSizeExtension(image.FileName, image.Length);
                if (imageValidation != null)
                    return BadRequest(new BaseResponse { Message = imageValidation, MessageCode = StatusCodes.Status406NotAcceptable });

                var imageResize = reSizeImage.ResizeImage(Image.Load(image.OpenReadStream()), 700, 700);
                dbPath = await UploadImageToBlobAsync(imageResize, "Images/MonitoringDevices");
                if (string.IsNullOrWhiteSpace(dbPath))
                    return StatusCode(StatusCodes.Status500InternalServerError, new BaseResponse { Message = "Failed to upload image.", MessageCode = StatusCodes.Status500InternalServerError });
            }

            var result = await _bll.Update(id, updateDto, dbPath);
            if (result.Success)
                return Ok(result);
            else
                return BadRequest(result);
        }

        [Route("[action]/{id}")]
        [HttpDelete]
        public async Task<ActionResult<IResponse<bool>>> Delete(int id)
        {
            var result = await _bll.Delete(id);
            if (result.Success)
            {
                return Ok(result);
            }
            else
            {
                return BadRequest(result);
            }
        }

        private async Task<string> UploadImageToBlobAsync(SixLabors.ImageSharp.Image image, string blobFolder)
        {
            var connectionString = _configuration["AzureBlob:ConnectionString"];
            if (string.IsNullOrWhiteSpace(connectionString))
                return null;

            var containerName = _configuration["AzureBlob:ContainerName"];
            if (string.IsNullOrWhiteSpace(containerName))
                containerName = "images";

            var blobPath = $"{blobFolder.Trim('/')}/{Guid.NewGuid():N}.jpg";
            var containerClient = new BlobContainerClient(connectionString, containerName);
            await containerClient.CreateIfNotExistsAsync(PublicAccessType.Blob);

            var blobClient = containerClient.GetBlobClient(blobPath);
            using var stream = new MemoryStream();
            image.SaveAsJpeg(stream);
            stream.Position = 0;

            await blobClient.UploadAsync(stream, new BlobUploadOptions
            {
                HttpHeaders = new BlobHttpHeaders { ContentType = "image/jpeg" }
            });

            return blobClient.Uri.ToString();
        }
    }
}
