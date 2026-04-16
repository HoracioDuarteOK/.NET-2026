import { useEffect, useMemo, useState } from 'react'

const API_BASE_URL = import.meta.env.VITE_API_BASE_URL ?? 'http://localhost:5078'

function formatDate(value) {
  return new Date(value).toLocaleDateString('es-UY')
}

function PaisSearch() {
  const [search, setSearch] = useState('')
  const [query, setQuery] = useState('')
  const [items, setItems] = useState([])
  const [loading, setLoading] = useState(false)
  const [error, setError] = useState('')

  useEffect(() => {
    const timeout = setTimeout(() => {
      setQuery(search.trim())
    }, 350)

    return () => clearTimeout(timeout)
  }, [search])

  useEffect(() => {
    const controller = new AbortController()

    async function loadPaises() {
      setLoading(true)
      setError('')

      try {
        const params = new URLSearchParams()
        if (query) {
          params.set('search', query)
        }

        const url = `${API_BASE_URL}/api/paises${params.toString() ? `?${params}` : ''}`
        const response = await fetch(url, { signal: controller.signal })

        if (!response.ok) {
          throw new Error('No se pudieron cargar los paises.')
        }

        const data = await response.json()
        setItems(data)
      } catch (err) {
        if (err.name !== 'AbortError') {
          setError('Ocurrio un error al consultar la API.')
          setItems([])
        }
      } finally {
        setLoading(false)
      }
    }

    loadPaises()

    return () => controller.abort()
  }, [query])

  const resultText = useMemo(() => {
    if (loading) {
      return 'Buscando...'
    }

    if (error) {
      return error
    }

    if (items.length === 0) {
      return 'No se encontraron paises para la busqueda actual.'
    }

    return `${items.length} resultado(s) encontrado(s).`
  }, [error, items.length, loading])

  return (
    <section className="container py-4 py-md-5">
      <div className="row justify-content-center">
        <div className="col-12 col-xl-10">
          <div className="card shadow-sm border-0">
            <div className="card-body p-4 p-md-5">
              <div className="mb-4">
                <span className="badge text-bg-primary mb-3">Ejercicio 4</span>
                <h1 className="display-6 fw-bold mb-3">Busqueda de paises con React</h1>
                <p className="text-secondary mb-0">
                  Esta pantalla consume la Web API del proyecto y permite buscar paises
                  por nombre con una interfaz adaptable a celular, tablet y escritorio.
                </p>
              </div>

              <div className="row g-3 align-items-end mb-3">
                <div className="col-12 col-md-9">
                  <label htmlFor="search" className="form-label fw-semibold">
                    Buscar por nombre
                  </label>
                  <input
                    id="search"
                    type="text"
                    className="form-control form-control-lg"
                    placeholder="Ejemplo: Argentina"
                    value={search}
                    onChange={(event) => setSearch(event.target.value)}
                  />
                </div>
                <div className="col-12 col-md-3">
                  <button
                    type="button"
                    className="btn btn-outline-secondary btn-lg w-100"
                    onClick={() => setSearch('')}
                  >
                    Limpiar
                  </button>
                </div>
              </div>

              <p
                className={`small mb-4 ${
                  error ? 'text-danger' : 'text-secondary'
                }`}
              >
                {resultText}
              </p>

              <div className="d-none d-md-block">
                <div className="table-responsive">
                  <table className="table table-striped table-hover align-middle mb-0">
                    <thead className="table-light">
                      <tr>
                        <th>ID</th>
                        <th>Nombre</th>
                        <th>Fecha de fundacion</th>
                        <th>Confederacion</th>
                        <th>Deporte</th>
                      </tr>
                    </thead>
                    <tbody>
                      {items.map((pais) => (
                        <tr key={pais.id}>
                          <td>{pais.id}</td>
                          <td>{pais.nombre}</td>
                          <td>{formatDate(pais.fechaFundacion)}</td>
                          <td>{pais.confederacion}</td>
                          <td>{pais.deporte}</td>
                        </tr>
                      ))}
                    </tbody>
                  </table>
                </div>
              </div>

              <div className="d-md-none">
                <div className="row g-3">
                  {items.map((pais) => (
                    <div key={pais.id} className="col-12">
                      <article className="card h-100 border-light-subtle">
                        <div className="card-body">
                          <div className="d-flex justify-content-between align-items-start gap-3 mb-2">
                            <h2 className="h5 mb-0">{pais.nombre}</h2>
                            <span className="badge text-bg-light">#{pais.id}</span>
                          </div>
                          <p className="mb-2 text-secondary">
                            Fundacion: {formatDate(pais.fechaFundacion)}
                          </p>
                          <p className="mb-1">
                            <span className="fw-semibold">Confederacion:</span>{' '}
                            {pais.confederacion}
                          </p>
                          <p className="mb-0">
                            <span className="fw-semibold">Deporte:</span> {pais.deporte}
                          </p>
                        </div>
                      </article>
                    </div>
                  ))}
                </div>
              </div>

              {!loading && !error && items.length === 0 && (
                <div className="alert alert-light border mt-4 mb-0" role="status">
                  No hay datos para mostrar.
                </div>
              )}
            </div>
          </div>
        </div>
      </div>
    </section>
  )
}

export default PaisSearch
