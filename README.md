# DisasterPredictionApi

## วิธีการรัน API
1. เปิด Visual Studio 2022
2. เลือก `Open a project or solution`
3. เปิดโฟลเดอร์ `DisasterPredictionApi`
4. Run ผ่าน `DisasterPredictionApi`

## Endpoint ตัวอย่าง
### 1. ดึงข้อมูลแผ่นดินไหว (USGS API)
Postman
```
curl -X GET http://localhost:5000/api/ExternalData/earthquakes
```

### 2. ดึงข้อมูลสภาพอากาศ (OpenWeather API)
```bash
curl -X GET "http://localhost:5000/api/ExternalData/weather?lat=ละติจูด&lon=ลองติจูด" 
```
> หมายเหตุ: ถ้าจะใช้งานจริง ให้แก้ในไฟล์ `appsettings.json` ตรง `"OpenWeatherMap": {"ApiKey": "YourKey"` เป็น API Key ของคุณ

## Dependencies
- .NET 8

