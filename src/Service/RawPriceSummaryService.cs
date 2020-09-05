using AutoMapper;
using com.Service.Interfaces;
using com.Shared.Core;
using Service.DataAccess.Interfaces;
using Service.DataAccess.Model;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace com.Service
{
    public class RawPriceSummaryService : IRawPriceSummaryService
    {
        private readonly ICurrentRequestData currentRequestData;
        private readonly IUnitOfWork unitOfWork;
        private readonly IMapper mapper;

        public RawPriceSummaryService(ICurrentRequestData currentRequestData, IUnitOfWork unitOfWork, IMapper mapper)

        {
            this.currentRequestData = currentRequestData;
            this.unitOfWork = unitOfWork;
            this.mapper = mapper;
        }


        public async Task<List<RawPriceSpecHourly>> RawPriceSummariesByHours(DateTime from, DateTime to)
        {
            return await unitOfWork.ReadRepository().RawPriceSummaryByHour(from, to);
        }

        public async Task<List<RawPriceSpecDaily>> RawPriceSummariesByDays(DateTime from, DateTime to)
        {
            return await unitOfWork.ReadRepository().RawPriceSummaryByDay(from, to);
        }

        public async Task<List<RawPriceSpecMonthly>> RawPriceSummariesByMonths(DateTime from, DateTime to)
        {
            return await unitOfWork.ReadRepository().RawPriceSummaryByMonthly(from, to);

        }

        public async Task<List<RawPriceBrandHourly>> RawPriceBrandByMonths(DateTime from, DateTime to)
        {
            return await unitOfWork.ReadRepository().RawPriceBrandByMonthly(from, to);
        }
    }
}
