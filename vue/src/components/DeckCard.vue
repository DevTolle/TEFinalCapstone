<template>
  <div class="card" style="width: 18rem;">
      <p>{{title}}</p>
      <button class="btn-primary"><router-link>Start Study Session</router-link></button>
  </div>
</template>

<script>
export default {
  props: {
      title: String,
      id: Number
  },
};
</script>

<style>

</style>