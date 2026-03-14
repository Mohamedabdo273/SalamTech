using Localization;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;
using SalamTech.API.Mail;
using SalamTech.BLL.BaseReponse;
using SalamTech.DTO;
using SalamTech.DTO.SMSRequest;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace SalamTech.API.SMS
{
    public class SMSService : ISMSService
    {
        private readonly SMSSettings _smsSettings;
        public SMSService(IOptions<SMSSettings> smsSettings)
        {
            _smsSettings = smsSettings.Value;
        }
        //public async Task<bool> SendSMSAsync(SMSRequestDto sMSRequestDto)
        //{
        //    HttpClient client = new HttpClient();

        //    sMSRequestDto.sendername =  _smsSettings.sendername;
        //    sMSRequestDto.username =  _smsSettings.username;
        //    sMSRequestDto.Password =  _smsSettings.Password;

        //    var responseMessage = await client.PostAsJsonAsync("https://smssmartegypt.com/sms/api/json/", sMSRequestDto);
        //    if (responseMessage.StatusCode == System.Net.HttpStatusCode.OK)
        //    {
        //        return true;
        //}
        //    else
        //    {
        //        return false;
        //    }

        //}
    
        public async Task<bool> SendSMSAsync(SMSRequestDto sMSRequestDto)
        {
            using (var client = new HttpClient())
            {
                string ww = "AccountId=550080028&Password=Vodafone.1&SenderName=salamtak&ReceiverMSISDN=" + sMSRequestDto.mobiles + "&SMSText=" + sMSRequestDto.message;
                string hmacValue = Controllers.UserController.Sha256HmacService.GetHash(ww); // Replace with actual key

                string input = "<SubmitSMSRequest xmlns=\"http://www.edafa.com/web2sms/sms/model/\"><AccountId>550080028</AccountId><Password>Vodafone.1</Password><SecureHash>" + hmacValue + "</SecureHash><SMSList><SenderName>salamtak</SenderName><ReceiverMSISDN>" + sMSRequestDto.mobiles + "</ReceiverMSISDN><SMSText>" + sMSRequestDto.message + "</SMSText></SMSList></SubmitSMSRequest>";
                // Set endpoint URL, authentication header, and content type
                client.BaseAddress = new Uri("https://e3len.vodafone.com.eg/web2sms/sms/submit/");

                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/xml"));

                //XmlDocument xDoc = new XmlDocument();
                
                //xDoc.LoadXml(input);

                // Calculate HMAC (placeholder)

                // Add HMAC header if required

                // Create XML content
                var content = new StringContent(input, Encoding.UTF8, "application/xml");
                var post = await client.PostAsync(client.BaseAddress, content);
                if (post != null && post.IsSuccessStatusCode)
                {

                    var res = await post.Content.ReadAsStringAsync();
                    //var str = res.Result;
                    //return res.ToString();
                    return true;

                }
                return false;

            }
            //try
            //{
            //    var smsRequestData = new SMSRequestData
            //    {
            //        AccountId = "550080028",
            //        Password = "Vodafone.1",
            //        SecretKey = "7513EC415EFD43E0805F56A3B79EFE78",
            //        SenderName = "salamtak",
            //        Mobiles = sMSRequestDto.mobiles,
            //        Message=  sMSRequestDto.message
            //    };
            //    // Construct XML request
            //    string xmlRequest = ConstructXmlRequest(smsRequestData);

            //    using (HttpClient httpClient = new HttpClient())
            //    {
            //        var content = new StringContent(xmlRequest, Encoding.UTF8, "application/xml");

            //        var response = await httpClient.PostAsync("https://e3len.vodafone.com.eg/web2sms/sms/submit/", content);

            //        return response.IsSuccessStatusCode;
            //    }
            //}
            //catch (Exception ex)
            //{
            //    // Log exception
            //    Console.WriteLine($"An error occurred while sending SMS: {ex.Message}");
            //    return false;
            //}
        }

        private string ConstructXmlRequest(SMSRequestData smsRequestData)
        {
            StringBuilder xmlBuilder = new StringBuilder();
            xmlBuilder.Append("<?xml version=\"1.0\" encoding=\"UTF-8\"?>");
            xmlBuilder.Append("<SubmitSMSRequest xmlns=\"http://www.edafa.com/web2sms/sms/model/\">");
            xmlBuilder.AppendFormat("<AccountId>{0}</AccountId>", smsRequestData.AccountId);
            xmlBuilder.AppendFormat("<Password>{0}</Password>", smsRequestData.Password);
            xmlBuilder.AppendFormat("<SecureHash>{0}</SecureHash>", smsRequestData.SecretKey);
            xmlBuilder.Append("<SMSList>");
            xmlBuilder.AppendFormat("<SenderName>{0}</SenderName>", smsRequestData.SenderName);
            xmlBuilder.AppendFormat("<ReceiverMSISDN>{0}</ReceiverMSISDN>", smsRequestData.Mobiles);
            xmlBuilder.AppendFormat("<SMSText>{0}</SMSText>", smsRequestData.Message);
            xmlBuilder.Append("</SMSList>");
            xmlBuilder.Append("</SubmitSMSRequest>");

            return xmlBuilder.ToString();
        }


    }
}
