import { RoleTypeValues } from "@features/auth/models/constants/role-type.const";
import { CurrentUserBase } from "./current-user-base";
import { BillingAddressDto } from "./billing-address-dto";

export interface CurrentCompany extends CurrentUserBase{
  role: typeof RoleTypeValues.Company;

  publicName: string;
  websiteUrl: string | null;
  billingData: CompanyBillingDataDto  | null
  hasBillingData: boolean
}

export interface CompanyBillingDataDto
{
  nip: string,
  name: string,
  companyAddress: BillingAddressDto
}
