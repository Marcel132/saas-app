export interface RegisterCompanyRequest {
  email: string,
  password: string,
  publicName: string,
  phone: string | null,
  bio: string | null,
  websiteUrl: string | null
}
