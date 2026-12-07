using AutoMapper;
using Discount.Application.Protos;
using Discount.Core.Entities;
using Discount.Core.Repositories;
using Grpc.Core;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Discount.Application.Commands
{
    public class UpdateDiscountCommand : IRequest<CouponModel>
    {
        public CouponModel CouponModel { get; set; }
        public UpdateDiscountCommand(CouponModel couponModel)
        {
            CouponModel = couponModel;
        }
    }
    public class UpdateDiscountCommandHandler(IDiscountRepository discountRepository, IMapper mapper) : IRequestHandler<UpdateDiscountCommand, CouponModel>
    {
        public async Task<CouponModel> Handle(UpdateDiscountCommand request, CancellationToken cancellationToken)
        {
            var coupon = mapper.Map<Coupon>(request.CouponModel);
            if (await discountRepository.UpdateDiscount(coupon))
            {
                return request.CouponModel;
            }
            throw new RpcException(new Status(StatusCode.Unknown, $"I didn't able TO Updat Entity For Discount "));
        }
    }
}
