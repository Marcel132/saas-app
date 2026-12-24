import { RoleType } from "@features/auth/models/constants/role-type.const";
import { CurrentCompany } from "./current-company";
import { CurrentPentester } from "./current-pentester";

export interface CurrentUserBase {
  id: string,
  email: string,
  role: RoleType,
  phone: string,

  bio: string | null,

  isActive: boolean,
  createdAt: string,

  roles: string[],
  permissions: string[],
}

export type CurrentUser =
  | CurrentPentester
  | CurrentCompany;
