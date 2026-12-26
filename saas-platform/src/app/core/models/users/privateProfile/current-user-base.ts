import { RoleType } from "@features/auth/models/constants/role-type.const";
import { CurrentCompany } from "./current-company";
import { CurrentPentester } from "./current-pentester";

export interface CurrentUserBase {
  userId: string,
  email: string,
  role: RoleType,

  phone: string | null,
  bio: string | null,


  isActive: boolean,
  createdAt: string,
}

export type CurrentUser =
  | CurrentPentester
  | CurrentCompany;
