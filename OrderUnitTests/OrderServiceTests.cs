using Moq;
using OrderAPi.DTO;
using OrderAPi.Interfaces;
using OrderAPi.Models;
using OrderAPI.Services;

namespace OrderUnitTests
{
    public class OrderServiceTests
    {
        [Fact]
        public async Task CreateOrderAsync_Should_Create_Order_When_Request_Is_Valid()
        {
            var repositoryMock = new Mock<IOrderRepository>();
            var service = new OrderService(repositoryMock.Object);

            var request = new CreateOrderDTO
            {
                CustomerName = "Test",
                CustomerEmail = "test@test.com",
                DiscountPercent = 10,
                Items = new List<OrderItem>
                {
                    new OrderItem
                    {
                        ProductName = "Product 1",
                        Quantity = 2,
                        Price = 100
                    },
                    new OrderItem
                    {
                        ProductName = "Product 2",
                        Quantity = 1,
                        Price = 200
                    }
                }
            };

            var result = await service.CreateOrderAsync(request);

            Assert.NotNull(result);
            Assert.Equal("test@test.com", result.CustomerEmail);
            Assert.Equal(400, result.TotalAmount);
            Assert.Equal(2, result.Items.Count);

            repositoryMock.Verify(r => r.SaveAsync(It.IsAny<Order>()), Times.Once);
        }

        [Fact]
        public async Task CreateOrderAsync_Should_Throw_When_Quantity_Is_Zero()
        {
            var repositoryMock = new Mock<IOrderRepository>();
            var service = new OrderService(repositoryMock.Object);

            var request = new CreateOrderDTO
            {
                CustomerName = "Test",
                CustomerEmail = "test@test.com",
                DiscountPercent = 10,
                Items = new List<OrderItem>
                {
                    new OrderItem
                    {
                        ProductName = "Product",
                        Quantity = 0,
                        Price = 100
                    }
                }
            };

            var exception = await Assert.ThrowsAsync<ArgumentException>(() => service.CreateOrderAsync(request));

            Assert.Equal("Item quantity must be greater than zero", exception.Message);
        }

        [Fact]
        public async Task CreateOrderAsync_Should_Throw_When_Order_Less_Than_100()
        {
            var repositoryMock = new Mock<IOrderRepository>();
            var service = new OrderService(repositoryMock.Object);

            var request = new CreateOrderDTO
            {
                CustomerName = "Test",
                CustomerEmail = "test@test.com",
                DiscountPercent = 0,
                Items = new List<OrderItem>
                {
                    new OrderItem
                    {
                        ProductName = "Product",
                        Quantity = 1,
                        Price = 50
                    }
                }
            };

            await Assert.ThrowsAsync<ArgumentException>(() => service.CreateOrderAsync(request));
        }

        [Fact]
        public async Task CreateOrderAsync_Should_Throw_When_Order_More_Than_100000()
        {
            var repositoryMock = new Mock<IOrderRepository>();
            var service = new OrderService(repositoryMock.Object);

            var request = new CreateOrderDTO
            {
                CustomerName = "Test",
                CustomerEmail = "test@test.com",
                DiscountPercent = 0,
                Items = new List<OrderItem>
                {
                    new OrderItem
                    {
                        ProductName = "Expensive",
                        Quantity = 1,
                        Price = 200000
                    }
                }
            };

            await Assert.ThrowsAsync<ArgumentException>(() => service.CreateOrderAsync(request));
        }

        [Fact]
        public async Task CreateOrderAsync_Should_Apply_VIP_Discount()
        {
            var repositoryMock = new Mock<IOrderRepository>();
            var service = new OrderService(repositoryMock.Object);

            var request = new CreateOrderDTO
            {
                CustomerName = "VIP",
                CustomerEmail = "vip@test.com",
                DiscountPercent = 10,
                Items = new List<OrderItem>
                {
                    new OrderItem
                    {
                        ProductName = "Product",
                        Quantity = 1,
                        Price = 6000
                    }
                }
            };

            var result = await service.CreateOrderAsync(request);

            Assert.Equal(6000, result.TotalAmount);

            Assert.Equal(5100, result.TotalPrice);
        }
    }
}