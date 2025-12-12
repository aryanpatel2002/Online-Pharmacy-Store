using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FluentAssertions;
using PharmacyAPI.Controllers;
using PharmacyAPI.Data;
using PharmacyAPI.DTOs;
using PharmacyAPI.Models;
using PharmacyAPI.Services.Interfaces;
using PharmacyAPI.Services.Implementations;
using Microsoft.Extensions.Configuration;
using Moq;

namespace PharmacyAPI.Tests;

public class CoreTests
{
    [Fact]
    public async Task AuthController_Register_ValidUser_ReturnsOk()
    {
        var options = new DbContextOptionsBuilder<PharmacyContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        using var context = new PharmacyContext(options);
        var mockJwtService = new Mock<IJwtService>();
        var controller = new AuthController(context, mockJwtService.Object);

        var request = new RegisterRequest
        {
            UserName = "testuser",
            Email = "test@example.com",
            Password = "password123",
            Role = "Customer"
        };

        var result = await controller.Register(request);

        result.Should().BeOfType<OkObjectResult>();
        context.Users.Should().HaveCount(1);
    }

    [Fact]
    public async Task AuthController_Login_InvalidCredentials_ReturnsUnauthorized()
    {
        var options = new DbContextOptionsBuilder<PharmacyContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        using var context = new PharmacyContext(options);
        var mockJwtService = new Mock<IJwtService>();
        var controller = new AuthController(context, mockJwtService.Object);

        var request = new LoginRequest
        {
            Email = "nonexistent@example.com",
            Password = "wrongpassword"
        };

        var result = await controller.Login(request);

        result.Should().BeOfType<UnauthorizedObjectResult>();
    }

    [Fact]
    public async Task MedicineController_GetAll_ReturnsOkWithMedicines()
    {
        var options = new DbContextOptionsBuilder<PharmacyContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        using var context = new PharmacyContext(options);
        context.Medicines.Add(new Medicine { Name = "Aspirin", Price = 10.50m });
        context.Medicines.Add(new Medicine { Name = "Ibuprofen", Price = 15.00m });
        await context.SaveChangesAsync();

        var controller = new MedicineController(context);
        var result = await controller.GetAll();

        result.Should().BeOfType<OkObjectResult>();
        var okResult = result as OkObjectResult;
        var medicines = okResult?.Value as List<Medicine>;
        medicines.Should().HaveCount(2);
    }

    [Fact]
    public async Task MedicineController_AddMedicine_ReturnsOk()
    {
        var options = new DbContextOptionsBuilder<PharmacyContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        using var context = new PharmacyContext(options);
        var controller = new MedicineController(context);
        var dto = new MedicineDto
        {
            Name = "Paracetamol",
            Description = "Pain reliever",
            Price = 8.99m,
            RequiresPrescription = false
        };

        var result = await controller.AddMedicine(dto);

        result.Should().BeOfType<OkObjectResult>();
        context.Medicines.Should().HaveCount(1);
    }

    [Fact]
    public async Task OrderController_CreateOrder_ValidRequest_ReturnsOk()
    {
        var options = new DbContextOptionsBuilder<PharmacyContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        using var context = new PharmacyContext(options);
        var controller = new OrderController(context);
        var orderRequest = new OrderRequestDto
        {
            UserId = 1,
            Items = new List<OrderItemDto>
            {
                new OrderItemDto { MedicineId = 1, Quantity = 2, Price = 10.50m }
            }
        };

        var result = await controller.CreateOrder(orderRequest);

        result.Should().BeOfType<OkObjectResult>();
        context.Orders.Should().HaveCount(1);
    }

    [Fact]
    public async Task OrderController_CreateOrder_NullRequest_ReturnsBadRequest()
    {
        var options = new DbContextOptionsBuilder<PharmacyContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        using var context = new PharmacyContext(options);
        var controller = new OrderController(context);

        var result = await controller.CreateOrder(null);

        result.Should().BeOfType<BadRequestObjectResult>();
    }

    [Fact]
    public async Task UserController_GetAllUsers_ReturnsOkWithUsers()
    {
        var options = new DbContextOptionsBuilder<PharmacyContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        using var context = new PharmacyContext(options);
        context.Users.Add(new User { UserName = "user1", Email = "user1@test.com", Role = "Customer" });
        context.Users.Add(new User { UserName = "user2", Email = "user2@test.com", Role = "Pharmacist" });
        await context.SaveChangesAsync();

        var controller = new UserController(context);
        var result = await controller.GetAllUsers();

        result.Should().BeOfType<OkObjectResult>();
        var okResult = result as OkObjectResult;
        var users = okResult?.Value as List<UserDto>;
        users.Should().HaveCount(2);
    }

    [Fact]
    public async Task UserController_UpdateRole_ValidUser_ReturnsOk()
    {
        var options = new DbContextOptionsBuilder<PharmacyContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        using var context = new PharmacyContext(options);
        var user = new User { UserName = "testuser", Email = "test@test.com", Role = "Customer" };
        context.Users.Add(user);
        await context.SaveChangesAsync();

        var controller = new UserController(context);
        var dto = new UpdateRoleDto { Role = "Pharmacist" };

        var result = await controller.UpdateRole(user.Id, dto);

        result.Should().BeOfType<OkObjectResult>();
        var updatedUser = await context.Users.FindAsync(user.Id);
        updatedUser?.Role.Should().Be("Pharmacist");
    }

    [Fact]
    public void JwtService_GenerateToken_ReturnsValidToken()
    {
        var mockConfig = new Mock<IConfiguration>();
        mockConfig.Setup(x => x["Jwt:Key"]).Returns("ThisIsASecretKeyForTestingPurposesOnly123456789");
        mockConfig.Setup(x => x["Jwt:Issuer"]).Returns("TestIssuer");
        mockConfig.Setup(x => x["Jwt:Audience"]).Returns("TestAudience");
        mockConfig.Setup(x => x["Jwt:ExpiryMinutes"]).Returns("60");

        var jwtService = new JwtService(mockConfig.Object);
        var user = new User
        {
            Id = 1,
            UserName = "testuser",
            Email = "test@example.com",
            Role = "Customer"
        };

        var token = jwtService.GenerateToken(user);

        token.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public void AuthController_Test_ReturnsOk()
    {
        var options = new DbContextOptionsBuilder<PharmacyContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        using var context = new PharmacyContext(options);
        var mockJwtService = new Mock<IJwtService>();
        var controller = new AuthController(context, mockJwtService.Object);

        var result = controller.Test();

        result.Should().BeOfType<OkObjectResult>();
    }
}