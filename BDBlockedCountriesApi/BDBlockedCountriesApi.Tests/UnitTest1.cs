using BDBlockedCountriesApi.Controllers;
using BDBlockedCountriesApi.Models.Dtos;
using BDBlockedCountriesApi.Repositories;
using BDBlockedCountriesApi.Services;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace BDBlockedCountriesApi.Tests
{
    public class UnitTest1
    {
        [Fact]
        public async Task CheckBlock_WhenCountryBlocked_LogsAttemptAndReturnsBlocked()
        {
            var geoMock = new Mock<IGeoService>();
            geoMock.Setup(g => g.LookupIpAsync("1.2.3.4", It.IsAny<CancellationToken>()))
                   .ReturnsAsync(new IpLookupResponse { Ip = "1.2.3.4", CountryCode = "EG" });

            var repo = new InMemoryBlockedCountriesRepository();
            repo.TryAdd(new BlockedCountry { CountryCode = "EG", CountryName = "Egypt" });

            var logRepo = new InMemoryBlockedAttemptsLogRepository();
            var controller = new IpController(geoMock.Object, repo, logRepo);

            var actionResult = await controller.CheckBlock("1.2.3.4");
            var result = actionResult as OkObjectResult;

            Assert.NotNull(result);
            Assert.Equal(200, result.StatusCode);
            dynamic body = result!.Value!;
            Assert.True((bool)body.blocked);
            Assert.Single(logRepo.GetAll());
        }
    }
}