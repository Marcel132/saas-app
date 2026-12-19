import { PagedRequestModel } from "../../../core/models/paged-request-model";
import { DEFAULT_PAGINATIONS } from "../../../shared/constants/pagination.constants";

export const ContractSortOption = {
  Newest: 'newest',
  Oldest: 'oldest',
  PriceAsc: 'priceAsc',
  PriceDesc: 'priceDesc',
 } as const;

export type ContractSortOption = typeof ContractSortOption[keyof typeof ContractSortOption];

export interface PublicContractRequestParamsModel extends PagedRequestModel {
  sortBy: ContractSortOption
}

export const INITIAL_PUBLIC_CONTRACT_REQUEST: Readonly<PublicContractRequestParamsModel> = {
  page: DEFAULT_PAGINATIONS.PAGE,
  pageSize: DEFAULT_PAGINATIONS.PAGE_SIZE,
  search: null,
  sortBy: 'newest',
};
