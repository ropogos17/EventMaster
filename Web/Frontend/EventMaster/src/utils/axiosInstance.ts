import axios from "axios";

export const axiosInstance = axios.create({
  baseURL:
    "https://eventmaster20250325175605-befsafhzgfebdzfv.germanywestcentral-01.azurewebsites.net/", // Replace with your API base URL
  timeout: 5000,
  headers: { "Content-Type": "application/json" },
});

axiosInstance.interceptors.request.use(
  function (config) {
    config.withCredentials = true;
    return config;
  },
  function (error) {
    return Promise.reject(error);
  },
);
