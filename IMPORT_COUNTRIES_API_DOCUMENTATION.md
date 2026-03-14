# Import Countries from Excel - API Documentation

## Endpoint
**POST** `/api/{culture}/LookUp/ImportCountriesFromExcel`

## Description
Imports countries from an Excel file into the database. The endpoint will skip any countries that already exist in the database (based on the Name field).

## Parameters
- **culture**: Language code (`en` or `ar`)
- **file**: Excel file (.xlsx or .xls) containing country data

## Excel File Format
The Excel file should have the following structure:

| Column A (Name) | Column B (NameAr) |
|-----------------|-------------------|
| Name            | NameAr            |
| United States   | الولايات المتحدة  |
| Egypt           | مصر               |
| Saudi Arabia    | المملكة العربية السعودية |

### Notes:
- **Row 1**: Header row (will be skipped)
- **Column 1 (Name)**: English name of the country (Required)
- **Column 2 (NameAr)**: Arabic name of the country (Required)
- If a country with the same Name already exists in the database, it will be skipped
- All new countries will be created with `Inactive = false` and `Isdefault = false`

## Request Example
```http
POST /api/en/LookUp/ImportCountriesFromExcel
Content-Type: multipart/form-data

file: [Excel File]
```

## Response Format

### Success Response
```json
{
  "success": true,
  "message": "Import completed. Success: 5, Duplicates: 2, Failed: 1",
  "data": {
    "successCount": 5,
    "duplicateCount": 2,
    "failedCount": 1,
    "duplicateNames": [
      "United States",
      "Egypt"
    ],
    "errorMessages": [
      "Row 8: Name (Arabic) is required"
    ]
  }
}
```

### Error Response
```json
{
  "success": false,
  "message": "Please provide a valid Excel file",
  "messageCode": 400
}
```

## Validation Rules
1. File must be provided
2. File must have `.xlsx` or `.xls` extension
3. Excel file must contain at least one worksheet
4. Excel file must have at least 2 rows (header + 1 data row)
5. Name (Column 1) is required for each row
6. NameAr (Column 2) is required for each row

## Result Details
- **successCount**: Number of countries successfully imported
- **duplicateCount**: Number of countries skipped because they already exist
- **failedCount**: Number of rows that failed validation or processing
- **duplicateNames**: List of country names that were skipped (already exist)
- **errorMessages**: List of error messages for failed rows

## Testing with Postman/Swagger
1. Set method to POST
2. Set URL: `http://localhost:port/api/en/LookUp/ImportCountriesFromExcel`
3. In Body tab, select form-data
4. Add key `file` with type File
5. Choose your Excel file
6. Send the request

## Sample Excel File
You can create a sample Excel file with this structure:
- Open Excel
- In cell A1, type: Name
- In cell B1, type: NameAr
- In cell A2, type: United Arab Emirates
- In cell B2, type: الإمارات العربية المتحدة
- Save as .xlsx file
- Upload using the API endpoint
