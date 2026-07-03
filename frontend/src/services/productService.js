import api from "./api";

export const productService = {
  getAll: () => api.get("/products"),
  getById: (id) => api.get(`/products/${id}`),
  create: (data) => api.post("/products", data),
  update: (id, data) => api.put(`/products/${id}`, data),
  remove: (id) => api.delete(`/products/${id}`)
}
//prouct service es un conjunto de funciones que interactúan con la API para realizar operaciones relacionadas con los productos, como obtener todos los productos, obtener un producto por su ID, crear un nuevo producto, actualizar un producto existente y eliminar un producto.