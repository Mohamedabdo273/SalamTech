using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SalamTech.DTO.PatientAccount
{
    public class GetPatientAccountDto
    {
        public int Id { get; set; }
        public int PatientId { get; set; }
        public string PatientFulltname { get; set; }
        public DateTime? Date { get; set; }
        public string Service { get; set; }
        public string DoctorName { get; set; }
        public decimal ServiceFee { get; set; }
        public decimal Paid { get; set; }
        public bool? Deleted { get; set; }

    }
    public class PatientAccountResponseDto
    {
        public List<GetPatientAccountDto> Data { get; set; }
        public decimal TotalServiceFee { get; set; }
        public decimal TotalPaid { get; set; }
    }
    public class InvoiceDtoResponseDto
    {
        public List<InvoiceDto> Data { get; set; }
        public decimal TotalServiceFee { get; set; }
        public decimal TotalPaid { get; set; }
    }
    public class GetPatientAccountFilterDto
    {
        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }
        public string PatientName { get; set; }
    }
    public class CreatePatientAccount : GetPatientAccountDto
    {

    }
    public class UpdatePatientAccount : GetPatientAccountDto
    {

    }
    public class PatientAccountInputDto
    {
        [Required]
        public int PatientAccountId { get; set; }
    }
    public class GetPatientAccountInputDto
    {

        public int Id { get; set; }

    }
    public class InvoiceDto
    {
        public int Id { get; set; }
        public int PatientId { get; set; }
        public int DoctorId { get; set; }
        public string PatientName { get; set; }
        public DateTime Date { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal PaidAmount { get; set; }
        public List<InvoiceItemDto> Items { get; set; }
    }
    public class InvoiceforPatientDto
    {
        public int Id { get; set; }
        public int PatientId { get; set; }
        public int DoctorId { get; set; }
        public string DoctorName { get; set; }
        public DateTime Date { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal PaidAmount { get; set; }
        public List<InvoiceItemDto> Items { get; set; }
    }
    public class InvoiceItemDto
    {
        public int Id { get; set; }
        public int InvoiceId { get; set; }
        public string Service { get; set; }
        public DateTime Date { get; set; }

        public decimal ServiceFee { get; set; }
        public decimal Paid { get; set; }
    }
    public class CreateInvoiceDto
    {
        public int PatientId { get; set; }
        public int DoctorId { get; set; }
        public DateTime Date { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal PaidAmount { get; set; }
        public List<InvoiceItemDto> Items { get; set; }
    }
    public class AddInvoiceItemsDto
    {
        [Required]
        public int InvoiceId { get; set; }

        public List<InvoiceItemDto> Items { get; set; }
    }
    public class EditInvoiceItemDto
    {
        [Required]
        public int InvoiceItemId { get; set; }
        [Required]
        public string Service { get; set; }
        [Required]
        public DateTime Date { get; set; }
        [Required]
        public decimal ServiceFee { get; set; }
        [Required]
        public decimal Paid { get; set; }
    }
    public class InvoiceItemInputDto
    {
        [Required]
        public int Id { get; set; }
    }

    public class SymptomDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }
    public class CreatePatientSymptomsDto
    {
        public int PatientId { get; set; }
        public int DoctorId { get; set; }
        public int AppointmentId { get; set; }
        public int Age { get; set; }
        public List<int> SymptomIds { get; set; }
        public string Comment { get; set; }
    }

    public class PatientSymptomsDto
    {
        public int Id { get; set; }
        public int PatientId { get; set; }
        public int DoctorId { get; set; }
        public int AppointmentId { get; set; }
        public int Age { get; set; }
        public List<SymptomDto> Symptoms { get; set; }
        public string Comment { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class PatientAppointmentDetailsDto
    {
        public int AppointmentId { get; set; }
        public DateTime AppointmentDate { get; set; }
        public string DoctorName { get; set; }
        public List<SymptomDto> Symptoms { get; set; }
        public string Comment { get; set; }
        public string DoctorResponse { get; set; }


    }

    public class AppointmentSymptomsDetailsDto
    {
        public int PatientSymptomId { get; set; }
        public int PatientId { get; set; }
        public string PatientName { get; set; }
        public int Age { get; set; }
        public List<SymptomDto> Symptoms { get; set; }
        public string Comment { get; set; }
        public bool DoctorResponded { get; set; }
        public string DoctorResponseText { get; set; }
    }

    public class DoctorResponseDto
    {
        public int Id { get; set; }
        public int PatientSymptomId { get; set; }
        public int DoctorId { get; set; }
        public string ResponseText { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsNotified { get; set; }

    }
    public class CreateDoctorResponseDto
    {
        public int PatientSymptomId { get; set; }
        public string ResponseText { get; set; }
    }

    public class DoctorResponseWithDoctorNameDto
    {
        public int Id { get; set; }
        public int PatientSymptomId { get; set; }
        public int DoctorId { get; set; }
        public string DoctorName { get; set; }
        public string ResponseText { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsNotified { get; set; }

    }
    public class DoctorResponseWithUnreadCountDto
    {
        public List<DoctorResponseWithDoctorNameDto> Responses { get; set; }
        public int UnreadCount { get; set; }
    }

    public class MarkAllResponsesDto
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public int Count { get; set; }
    }

}
