export const MaxValues = {
  url: 512,
  bio: 1000,
  phone: 30,
  pentesterProfile: {
    firstName: 100,
    lastName: 100,
    nickname: 100,
    business: {
      nip: 20,
      name: 512,
      companyAddress: 400,
    },
    privateData: {
      residentialAddress: 400,
    },
  },
} as const;
