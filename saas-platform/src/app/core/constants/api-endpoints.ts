import { environment } from "../../../environments/environment";

const domain = environment.apiUrl;

const authBase = `${domain}/auth`;
const usersBase = `${domain}/users`;
const contractsBase = `${domain}/contracts`;
const applicationsBase = `${domain}/applications`
const reportsBase = `${domain}/reports`

export const ApiEndpoints = {
  auth: {
    login: `${authBase}/login`,
    registerPentester: `${authBase}/register/pentester`,
    registerCompany: `${authBase}/register/company`,
    refreshToken: `${authBase}/refresh-token`,
    logout: `${authBase}/logout`
  },
  users: {
    // ---- PUBLIC PROFILES
    getPentesterProfileById: (userId: string) => `${usersBase}/pentesters/${userId}`,
    getCompanyProfileById: (userId: string) => `${usersBase}/companies/${userId}`,

    // ---- PRIVATE PROFILE
    getCurrentUserProfile: `${usersBase}/me`,
    deleteCurrentUser: `${usersBase}/me`,
    // ---- CURRENT USER
    getCurrentUserContracts: `${usersBase}/me/contracts`,
    getCurrentUserApplications: `${usersBase}/me/applications`,


    // ---- PENTESTERS UPDATE / UPSERT
    updateCurrentPentesterProfile: `${usersBase}/me/pentester`,
    upsertCurrentPentesterBusinessData: `${usersBase}/me/pentester/business`,
    upsertCurrentPentesterPrivateData: `${usersBase}/me/pentester/private-data`,

    // ---- COMPANIES UPDATE / UPSERT
    updateCurrentCompanyProfile: `${usersBase}/me/company`,
    upsertCurrentCompanyBillingData: `${usersBase}/me/company/billing`,


  },
  contracts: {
    public: `${contractsBase}/public`,
    byId: (contractId: number) => `${contractsBase}/${contractId}`,
    open: `${contractsBase}`,
    company: `${contractsBase}/company`,

    create: `${contractsBase}`,
    update: (contractId: number) => `${contractsBase}/${contractId}`,
    close: (contractId: number) => `${contractsBase}/${contractId}/close`,

    applications: (contractId: number) => `${contractsBase}/${contractId}/applications`,
    apply: (contractId: number) => `${contractsBase}/${contractId}/apply`,
  },
  applications: {
    accept: (applicationId: number) => `${applicationsBase}/${applicationId}/accept`,
    reject: (applicationId: number) => `${applicationsBase}/${applicationId}/reject`,
  },
  reports: {
    getPentester: `${reportsBase}/pentester`,
    getCompany: `${reportsBase}/company`,
    create: `${reportsBase}`
  }
} as const;
