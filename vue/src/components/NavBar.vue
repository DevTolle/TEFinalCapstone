<template>
  <div id="nav">
    <router-link class="nav-item" v-bind:to="{ name: 'home' }">
      <i class="fas fa-home"></i>
      <!-- This is a font awesome icon -->
      Home
    </router-link>
    <router-link
      class="nav-item"
      v-bind:to="{ name: 'register' }"
      v-if="!$store.state.token"
      >&nbsp;|&nbsp;Register</router-link
    >
    <router-link
      class="nav-item"
      v-bind:to="{ name: 'login' }"
      v-if="!$store.state.token"
    >
      &nbsp;|&nbsp;Login
    </router-link>
    <router-link
      class="nav-item"
      v-bind:to="{ name: 'logout' }"
      v-if="$store.state.token"
    >
      <i class="fa-light fa-right-to-bracket"></i>
      &nbsp;|&nbsp;Logout
    </router-link>
  </div>
</template>

<script>
export default {};
</script>

<style>
#nav {
  background: chocolate;
  padding: 4rem;
}

.nav-item {
  background: white;
  padding: 10px;
  font-weight: bold;
  font-size: 20px;
}
</style>