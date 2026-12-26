export const MAX_LENGTHS = {
  email: 256,
  password: 64,
  status: 50,
  profile: {
    url: 512,
    bio: 1000,
    phone: 30,
    nip: 40,
    pentester: {
      nickname: 100,
      business: {
        name: 512
      },
      privateData: {
        firstName: 100,
        lastName: 100,
        residentialAddress: 400
      }
    },
    company: {
      publicName: 100,
      billingData: {
        name: 512
      }
    },
    billingAddress: {
      countryCode: 2,
      city: 100,
      postalCode: 20,
      street: 100
    }
  },
} as const;
