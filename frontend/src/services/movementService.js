import api from "./api";

export const movementService = {
  getAll: () => api.get("/movements"),
  getById: (id) => api.get(`/movements/${id}`),
  create: (data) => api.post("/movements", data),
  update: (id, data) => api.put(`/movements/${id}`, data),
  remove: (id) => api.delete(`/movements/${id}`)
}