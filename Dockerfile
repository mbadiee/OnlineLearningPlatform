# ============================================================
# مرحله ۱: Build
# از Image رسمی .NET SDK برای کامپایل استفاده می‌کنیم
# ============================================================
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# ابتدا فقط فایل‌های csproj را کپی می‌کنیم
# دلیل: Docker هر لایه را cache می‌کند
# اگر فقط کد تغییر کرده باشد (نه پکیج‌ها)، restore دوباره اجرا نمی‌شود
COPY ["OnlineLearning.API/OnlineLearning.API.csproj", "OnlineLearning.API/"]
COPY ["OnlineLearning.Application/OnlineLearning.Application.csproj", "OnlineLearning.Application/"]
COPY ["OnlineLearning.Infrastructure/OnlineLearning.Infrastructure.csproj", "OnlineLearning.Infrastructure/"]
COPY ["OnlineLearning.Domain/OnlineLearning.Domain.csproj", "OnlineLearning.Domain/"]

# نصب پکیج‌های NuGet
RUN dotnet restore "OnlineLearning.API/OnlineLearning.API.csproj"

# حالا بقیه سورس کد را کپی می‌کنیم
COPY . .

# کامپایل و publish
WORKDIR "/src/OnlineLearning.API"
RUN dotnet publish "OnlineLearning.API.csproj" -c Release -o /app/publish --no-restore

# ============================================================
# مرحله ۲: Runtime
# فقط Runtime (نه SDK) — حجم Image بسیار کمتر می‌شود
# SDK: ~800MB  |  Runtime: ~200MB
# ============================================================
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

# کپی فایل‌های publish شده از مرحله Build
COPY --from=build /app/publish .

# پورت 8080 را باز می‌کنیم (پیش‌فرض ASP.NET در Docker)
EXPOSE 8080

# دستور اجرای برنامه
ENTRYPOINT ["dotnet", "OnlineLearning.API.dll"]
