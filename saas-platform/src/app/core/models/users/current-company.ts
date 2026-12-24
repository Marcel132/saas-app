import { RoleTypeValues } from "@features/auth/models/constants/role-type.const";
import { CurrentUserBase } from "./current-user-base";

export interface CurrentCompany extends CurrentUserBase{
  role: typeof RoleTypeValues.Company;

  nip: string;
  name: string;
  websiteUrl: string | null;
}
