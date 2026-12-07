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
    public class GetDiscountByNameQuery: IRequest<CouponModel>
    {
        public string ProductName { get; set; }
        public GetDiscountByNameQuery(string productName)
        {
            ProductName = productName;
        }
    }
    public class GetDiscountByNameQueryHandler(IDiscountRepository discountRepository,IMapper mapper) 
        : IRequestHandler<GetDiscountByNameQuery, CouponModel>
    {
        public async Task<CouponModel> Handle(GetDiscountByNameQuery request, CancellationToken cancellationToken)
        {
            var entity = await discountRepository.GetDiscountByName(request.ProductName);
            if (entity==null)
            {
                throw new RpcException(new Status(StatusCode.NotFound, $"Discount Not Found For {request.ProductName}"));
                mapper.Map<CouponModel>(entity);
            }
        }
    }
}
