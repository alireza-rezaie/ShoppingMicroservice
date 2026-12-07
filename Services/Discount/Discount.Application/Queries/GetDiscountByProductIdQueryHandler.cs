using AutoMapper;
using Discount.Application.Protos;
using Discount.Core.Repositories;
using Grpc.Core;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Discount.Application.Queries
{
    public class GetDiscountByProductIdQuery : IRequest<CouponModel>
    {
        public string ProductId { get; set; }
        public GetDiscountByProductIdQuery(string productId)
        {
            ProductId = productId;
        }
    }
    public class GetDiscountByProductIdQueryHandler(IDiscountRepository discountRepository,IMapper mapper) : IRequestHandler<GetDiscountByProductIdQuery, CouponModel>
    {
        public async Task<CouponModel> Handle(GetDiscountByProductIdQuery request, CancellationToken cancellationToken)
        {
            var entity = await discountRepository.GetDiscountById(request.ProductId);
            if (entity == null)
                throw new RpcException(new Status(StatusCode.NotFound, $"Discount Not Found For {request.ProductId}"));

            return mapper.Map<CouponModel>(entity);
        }
    }
}
